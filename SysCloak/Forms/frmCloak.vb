'--------------------------------------------------------------------------------------------------
' SysCloak: frmCloak.vb: main window (navigation, info and user cards, theme switch)
'    © 2026 Remus Rigo
'       v1.1.20261208
'--------------------------------------------------------------------------------------------------

Imports SysCloak.API

Public Class frmCloak

   ' System menu (title bar right-click / Alt+Space): custom command id, multiple of 16 and below &HF000
   Private Const SC_ABOUT As Integer = &H1000

   ' Segoe MDL2 Assets icons
   Private Const GlyphShield As Char = ChrW(&HEA18)
   Private Const GlyphRobot As Char = ChrW(&HE99A)
   Private Const GlyphContact As Char = ChrW(&HE77B)
   Private Const GlyphGlobe As Char = ChrW(&HE774)
   Private Const GlyphList As Char = ChrW(&HE8FD)

   Private Sub frmCloak_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      ' Info card
      Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
      picLogo.Image = LoadEmbeddedImage("SysCloak.png")
      lblAppName.Text = appName
      lblVersion.Text = $"{appVersion} · build {appBuild}"

      ' Navigation
      btnPrivacy.Glyph = GlyphShield
      btnAI.Glyph = GlyphRobot
      btnHosts.Glyph = GlyphList
      btnDNS.Glyph = GlyphGlobe

      ' User card
      lblUserName.Text = Environment.UserName
      lblPrivilegesIcon.Font = GlyphFont(8.25F)
      If IsAppElevated() Then
         lblPrivilegesIcon.Text = GlyphShield
         lblPrivileges.Text = "Admin, elevated"
      ElseIf IsUserAdmin() Then
         lblPrivilegesIcon.Text = GlyphShield
         lblPrivileges.Text = "Admin, not elevated"
      Else
         lblPrivilegesIcon.Text = GlyphContact
         lblPrivileges.Text = "Standard user"
      End If

      ' Theme
      swTheme.Checked = CurrentTheme.IsDark
      AddHandler ThemeChanged, AddressOf OnThemeChanged
      ApplyTheme(Me)

      ShowForm(frmPrivacy, btnPrivacy)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' System menu: add a separator and "About" (runs again if the window handle is recreated)
   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      Dim hMenu As IntPtr = GetSystemMenu(Handle, False)
      If hMenu <> IntPtr.Zero Then
         AppendMenu(hMenu, MF_SEPARATOR, 0, Nothing)
         AppendMenu(hMenu, MF_STRING, CUInt(SC_ABOUT), $"&About {appName}...")
      End If
   End Sub

   Protected Overrides Sub WndProc(ByRef m As Message)
      If m.Msg = WM_SYSCOMMAND AndAlso (m.WParam.ToInt64() And &HFFF0) = SC_ABOUT Then
         Using frm As New frmAbout()
            ApplyTheme(frm)
            frm.ShowDialog(Me)
         End Using
         Return
      End If
      MyBase.WndProc(m)
   End Sub

   Private Sub frmCloak_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      RemoveHandler ThemeChanged, AddressOf OnThemeChanged
   End Sub

   Private Sub OnThemeChanged(sender As Object, e As EventArgs)
      swTheme.Checked = CurrentTheme.IsDark
      ApplyTheme(Me)
   End Sub

   Private Sub swTheme_CheckedChanged(sender As Object, e As EventArgs) Handles swTheme.CheckedChanged
      SetTheme(If(swTheme.Checked, Theme.Dark, Theme.Light))
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Show a page in the content area and mark its navigation button
   Private Sub ShowForm(frm As Form, navButton As ctrlNavButton)
      btnPrivacy.Selected = (navButton Is btnPrivacy)
      btnAI.Selected = (navButton Is btnAI)
      btnHosts.Selected = (navButton Is btnHosts)
      btnDNS.Selected = (navButton Is btnDNS)

      frm.TopLevel = False
      frm.FormBorderStyle = FormBorderStyle.None
      frm.Dock = DockStyle.Fill
      pnlPlaceholder.Controls.Clear()
      pnlPlaceholder.Controls.Add(frm)
      ApplyTheme(frm)
      frm.Show()
   End Sub

   Private Sub btnPrivacy_Click(sender As Object, e As EventArgs) Handles btnPrivacy.Click
      ShowForm(frmPrivacy, btnPrivacy)
   End Sub

   Private Sub btnAI_Click(sender As Object, e As EventArgs) Handles btnAI.Click
      ShowForm(frmAI, btnAI)
   End Sub

   Private Sub btnHosts_Click(sender As Object, e As EventArgs) Handles btnHosts.Click
      ShowForm(frmHosts, btnHosts)
   End Sub

   Private Sub btnDNS_Click(sender As Object, e As EventArgs) Handles btnDNS.Click
      ShowForm(frmDNS, btnDNS)
   End Sub
End Class
