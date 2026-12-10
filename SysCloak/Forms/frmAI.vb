'--------------------------------------------------------------------------------------------------
' SysCloak: frmAI.vb: A.I. options
'    © 2026 Remus Rigo
'       v1.4.20261211
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

Public Class frmAI

   ' New RegOption(hive, key, valueName, cloakValue, defaultValue, group, item, isChecked, requiresAdminPrivileges)
   Private ReadOnly lstAI As New List(Of RegOption)
   Private ReadOnly log As New Logger(appName)
   Private HKCU As RegistryKey = Registry.CurrentUser
   Private HKLM As RegistryKey = Registry.LocalMachine

   Private ReadOnly lstBackgroundAccessApplications As New List(Of RegOption) From {
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "DisabledByUser", 1, 0, "Background Access Applications", "Disable Copilot background access", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "Disabled", 1, 0, "Background Access Applications", "Disable Copilot background access", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "SleepDisabled", 1, 0, "Background Access Applications", "Disable Copilot background access while sleeping", True, False)
   }

   Private Sub frmAI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lstAI.AddRange(lstBackgroundAccessApplications)

      lvAI.SetOptions(lstAI)
   End Sub

   Private Sub lvAI_CheckedChanged(sender As Object, e As EventArgs) Handles lvAI.CheckedChanged
      lblItems.Text = $"Selected {lvAI.CheckedCount} items of {lvAI.TotalCount} Total items"
   End Sub

   Private Sub txtBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles txtBoxSearch.TextChanged
      lvAI.Filter = txtBoxSearch.Text
   End Sub

   Private Sub txtBoxSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBoxSearch.KeyDown
      If e.KeyCode = Keys.Escape Then ' Esc clears the search
         txtBoxSearch.Clear()
         e.SuppressKeyPress = True
      End If
   End Sub

   Private Sub btnRun_Click(sender As Object, e As EventArgs) Handles btnRun.Click
      btnRun.Enabled = False
      Try
         Dim failed As Integer = RunOptions(lvAI, pbActions, log)
         If failed > 0 Then
            MessageBox.Show($"{failed} option(s) could not be applied. See the log for details.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         End If
      Finally
         btnRun.Enabled = True
      End Try
   End Sub

End Class
