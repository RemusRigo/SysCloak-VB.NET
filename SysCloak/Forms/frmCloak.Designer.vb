<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCloak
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
      StatusStrip = New StatusStrip()
      pnlPlaceholder = New Panel()
      pnlNav = New Panel()
      btnDNS = New ctrlNavButton()
      btnHosts = New ctrlNavButton()
      pnlInfo = New ctrlCard()
      picLogo = New PictureBox()
      lblAppName = New Label()
      lblVersion = New Label()
      btnPrivacy = New ctrlNavButton()
      btnAI = New ctrlNavButton()
      pnlUser = New ctrlCard()
      lblUserName = New Label()
      lblPrivilegesIcon = New Label()
      lblPrivileges = New Label()
      swTheme = New ctrlThemeSwitch()
      pnlNav.SuspendLayout()
      pnlInfo.SuspendLayout()
      CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
      pnlUser.SuspendLayout()
      SuspendLayout()
      ' 
      ' StatusStrip
      ' 
      StatusStrip.Location = New Point(0, 518)
      StatusStrip.Name = "StatusStrip"
      StatusStrip.Size = New Size(1000, 22)
      StatusStrip.TabIndex = 0
      StatusStrip.Text = "StatusStrip1"
      ' 
      ' pnlPlaceholder
      ' 
      pnlPlaceholder.Dock = DockStyle.Fill
      pnlPlaceholder.Location = New Point(210, 0)
      pnlPlaceholder.Name = "pnlPlaceholder"
      pnlPlaceholder.Padding = New Padding(12)
      pnlPlaceholder.Size = New Size(790, 518)
      pnlPlaceholder.TabIndex = 2
      ' 
      ' pnlNav
      ' 
      pnlNav.Controls.Add(btnDNS)
      pnlNav.Controls.Add(btnHosts)
      pnlNav.Controls.Add(pnlInfo)
      pnlNav.Controls.Add(btnPrivacy)
      pnlNav.Controls.Add(btnAI)
      pnlNav.Controls.Add(pnlUser)
      pnlNav.Dock = DockStyle.Left
      pnlNav.Location = New Point(0, 0)
      pnlNav.Name = "pnlNav"
      pnlNav.Size = New Size(210, 518)
      pnlNav.TabIndex = 1
      pnlNav.Tag = "nav"
      ' 
      ' btnDNS
      ' 
      btnDNS.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      btnDNS.FlatStyle = FlatStyle.Flat
      btnDNS.Location = New Point(12, 218)
      btnDNS.Name = "btnDNS"
      btnDNS.Size = New Size(186, 38)
      btnDNS.TabIndex = 5
      btnDNS.Text = "&DNS"
      ' 
      ' btnHosts
      ' 
      btnHosts.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      btnHosts.FlatStyle = FlatStyle.Flat
      btnHosts.Location = New Point(12, 176)
      btnHosts.Name = "btnHosts"
      btnHosts.Size = New Size(186, 38)
      btnHosts.TabIndex = 4
      btnHosts.Text = "&Hosts"
      ' 
      ' pnlInfo
      ' 
      pnlInfo.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      pnlInfo.Controls.Add(picLogo)
      pnlInfo.Controls.Add(lblAppName)
      pnlInfo.Controls.Add(lblVersion)
      pnlInfo.Location = New Point(12, 5)
      pnlInfo.Name = "pnlInfo"
      pnlInfo.Size = New Size(186, 64)
      pnlInfo.TabIndex = 0
      ' 
      ' picLogo
      ' 
      picLogo.Location = New Point(12, 12)
      picLogo.Name = "picLogo"
      picLogo.Size = New Size(40, 40)
      picLogo.SizeMode = PictureBoxSizeMode.Zoom
      picLogo.TabIndex = 0
      picLogo.TabStop = False
      ' 
      ' lblAppName
      ' 
      lblAppName.AutoSize = True
      lblAppName.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
      lblAppName.Location = New Point(60, 11)
      lblAppName.Name = "lblAppName"
      lblAppName.Size = New Size(74, 21)
      lblAppName.TabIndex = 1
      lblAppName.Text = "SysCloak"
      ' 
      ' lblVersion
      ' 
      lblVersion.AutoSize = True
      lblVersion.Font = New Font("Segoe UI", 8.25F)
      lblVersion.Location = New Point(61, 35)
      lblVersion.Name = "lblVersion"
      lblVersion.Size = New Size(27, 13)
      lblVersion.TabIndex = 2
      lblVersion.Tag = "secondary"
      lblVersion.Text = "v1.0"
      ' 
      ' btnPrivacy
      ' 
      btnPrivacy.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      btnPrivacy.FlatStyle = FlatStyle.Flat
      btnPrivacy.Location = New Point(12, 92)
      btnPrivacy.Name = "btnPrivacy"
      btnPrivacy.Size = New Size(186, 38)
      btnPrivacy.TabIndex = 1
      btnPrivacy.Text = "&Privacy"
      ' 
      ' btnAI
      ' 
      btnAI.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      btnAI.FlatStyle = FlatStyle.Flat
      btnAI.Location = New Point(12, 134)
      btnAI.Name = "btnAI"
      btnAI.Size = New Size(186, 38)
      btnAI.TabIndex = 2
      btnAI.Text = "&A.I."
      ' 
      ' pnlUser
      ' 
      pnlUser.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pnlUser.Controls.Add(lblUserName)
      pnlUser.Controls.Add(lblPrivilegesIcon)
      pnlUser.Controls.Add(lblPrivileges)
      pnlUser.Controls.Add(swTheme)
      pnlUser.Location = New Point(12, 454)
      pnlUser.Name = "pnlUser"
      pnlUser.Size = New Size(186, 60)
      pnlUser.TabIndex = 3
      ' 
      ' lblUserName
      ' 
      lblUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblUserName.AutoEllipsis = True
      lblUserName.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
      lblUserName.Location = New Point(12, 11)
      lblUserName.Name = "lblUserName"
      lblUserName.Size = New Size(134, 19)
      lblUserName.TabIndex = 0
      lblUserName.Text = "User"
      ' 
      ' lblPrivilegesIcon
      ' 
      lblPrivilegesIcon.Location = New Point(12, 32)
      lblPrivilegesIcon.Name = "lblPrivilegesIcon"
      lblPrivilegesIcon.Size = New Size(14, 16)
      lblPrivilegesIcon.TabIndex = 1
      lblPrivilegesIcon.Tag = "secondary"
      lblPrivilegesIcon.TextAlign = ContentAlignment.MiddleCenter
      ' 
      ' lblPrivileges
      ' 
      lblPrivileges.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblPrivileges.AutoEllipsis = True
      lblPrivileges.Font = New Font("Segoe UI", 8.25F)
      lblPrivileges.Location = New Point(28, 32)
      lblPrivileges.Name = "lblPrivileges"
      lblPrivileges.Size = New Size(122, 16)
      lblPrivileges.TabIndex = 2
      lblPrivileges.Tag = "secondary"
      lblPrivileges.Text = "Standard user"
      ' 
      ' swTheme
      ' 
      swTheme.AccessibleName = "Switch to dark theme"
      swTheme.AccessibleRole = AccessibleRole.PushButton
      swTheme.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      swTheme.Location = New Point(150, 16)
      swTheme.Name = "swTheme"
      swTheme.Size = New Size(28, 28)
      swTheme.TabIndex = 3
      ' 
      ' frmCloak
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(1000, 540)
      Controls.Add(pnlPlaceholder)
      Controls.Add(pnlNav)
      Controls.Add(StatusStrip)
      Margin = New Padding(4, 3, 4, 3)
      MinimumSize = New Size(900, 520)
      Name = "frmCloak"
      StartPosition = FormStartPosition.CenterScreen
      Text = "SysCloak"
      pnlNav.ResumeLayout(False)
      pnlInfo.ResumeLayout(False)
      pnlInfo.PerformLayout()
      CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
      pnlUser.ResumeLayout(False)
      ResumeLayout(False)
      PerformLayout()

   End Sub

   Friend WithEvents StatusStrip As StatusStrip
   Friend WithEvents pnlPlaceholder As Panel
   Friend WithEvents pnlNav As Panel
   Friend WithEvents pnlInfo As ctrlCard
   Friend WithEvents picLogo As PictureBox
   Friend WithEvents lblAppName As Label
   Friend WithEvents lblVersion As Label
   Friend WithEvents btnPrivacy As ctrlNavButton
   Friend WithEvents btnAI As ctrlNavButton
   Friend WithEvents pnlUser As ctrlCard
   Friend WithEvents lblUserName As Label
   Friend WithEvents lblPrivilegesIcon As Label
   Friend WithEvents lblPrivileges As Label
   Friend WithEvents swTheme As ctrlThemeSwitch
   Friend WithEvents btnDNS As ctrlNavButton
   Friend WithEvents btnHosts As ctrlNavButton
End Class
