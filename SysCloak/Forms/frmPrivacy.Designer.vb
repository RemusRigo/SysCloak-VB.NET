<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPrivacy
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
      components = New ComponentModel.Container()
      lvPrivacy = New ctrlOptionList()
      btnRun = New ctrlButton()
      pbActions = New ctrlProgressBar()
      pnlTools = New Panel()
      lblItems = New Label()
      txtBoxSearch = New ctrlSearchBox()
      pnlTools.SuspendLayout()
      SuspendLayout()
      ' 
      ' lvPrivacy
      ' 
      lvPrivacy.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvPrivacy.AutoScroll = True
      lvPrivacy.Location = New Point(1, 51)
      lvPrivacy.Margin = New Padding(4, 3, 4, 3)
      lvPrivacy.Name = "lvPrivacy"
      lvPrivacy.Size = New Size(784, 283)
      lvPrivacy.TabIndex = 0
      lvPrivacy.TabStop = True
      ' 
      ' btnRun
      ' 
      btnRun.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnRun.FlatStyle = FlatStyle.Flat
      btnRun.Location = New Point(732, 337)
      btnRun.Margin = New Padding(4, 3, 4, 3)
      btnRun.Name = "btnRun"
      btnRun.Size = New Size(50, 23)
      btnRun.TabIndex = 1
      btnRun.Text = "&Run"
      btnRun.UseVisualStyleBackColor = True
      ' 
      ' pbActions
      ' 
      pbActions.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pbActions.Location = New Point(3, 338)
      pbActions.Name = "pbActions"
      pbActions.Size = New Size(722, 20)
      pbActions.TabIndex = 2
      ' 
      ' pnlTools
      ' 
      pnlTools.Controls.Add(txtBoxSearch)
      pnlTools.Controls.Add(lblItems)
      pnlTools.Dock = DockStyle.Top
      pnlTools.Location = New Point(0, 0)
      pnlTools.Name = "pnlTools"
      pnlTools.Size = New Size(784, 45)
      pnlTools.TabIndex = 3
      ' 
      ' lblItems
      ' 
      lblItems.AutoSize = True
      lblItems.Location = New Point(12, 14)
      lblItems.Name = "lblItems"
      lblItems.Size = New Size(178, 15)
      lblItems.TabIndex = 0
      lblItems.Text = "Selected # items of # Total items"
      ' 
      ' txtBoxSearch
      ' 
      txtBoxSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      txtBoxSearch.Location = New Point(585, 11)
      txtBoxSearch.Name = "txtBoxSearch"
      txtBoxSearch.Size = New Size(187, 23)
      txtBoxSearch.TabIndex = 1
      ' 
      ' frmPrivacy
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(784, 361)
      Controls.Add(pnlTools)
      Controls.Add(pbActions)
      Controls.Add(btnRun)
      Controls.Add(lvPrivacy)
      Margin = New Padding(4, 3, 4, 3)
      Name = "frmPrivacy"
      Text = "Privacy"
      pnlTools.ResumeLayout(False)
      pnlTools.PerformLayout()
      ResumeLayout(False)

   End Sub

   Friend WithEvents lvPrivacy As ctrlOptionList
   Friend WithEvents btnRun As ctrlButton
   Friend WithEvents pbActions As ctrlProgressBar
   Friend WithEvents pnlTools As Panel
   Friend WithEvents txtBoxSearch As ctrlSearchBox
   Friend WithEvents lblItems As Label
End Class
