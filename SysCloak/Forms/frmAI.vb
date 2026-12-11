'--------------------------------------------------------------------------------------------------
' SysCloak: frmAI.vb: A.I. options
'    © 2026 Remus Rigo
'       v1.4.20261211
'--------------------------------------------------------------------------------------------------

Imports System.Windows.Forms.Design.AxImporter
Imports Microsoft.Win32

Public Class frmAI

   ' New RegOption(hive, key, valueName, cloakValue, defaultValue, group, item, isChecked, requiresAdminPrivileges)
   Private ReadOnly lstAI As New List(Of RegOption)
   Private ReadOnly log As New Logger(appName)
   Private HKCU As RegistryKey = Registry.CurrentUser
   Private HKLM As RegistryKey = Registry.LocalMachine

   '-----------------------------------------------------------------------------------------------
   Private Sub BuildItems()

      Dim lstBackgroundAccessApplications As New List(Of RegOption) From {
         New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "DisabledByUser", 1, 0, "Background Access Applications", "Disable Copilot background access", True, False),
         New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "Disabled", 1, 0, "Background Access Applications", "Disable Copilot background access", True, False),
         New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.Copilot_8wekyb3d8bbwe", "SleepDisabled", 1, 0, "Background Access Applications", "Disable Copilot background access while sleeping", True, False)
      }
      lstAI.AddRange(lstBackgroundAccessApplications)

      Dim lstPoliciesWindowsAI As New List(Of RegOption) From {
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "AllowRecallEnablement", 0, 1, "Windows AI", "Allow Recall Enablement", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "AllowRecallEnablement", 0, 1, "Windows AI", "Allow Recall Enablement", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "AllowRecallExport", 0, 1, "Windows AI", "Allow export of Recall data", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgentConnectors", 1, 0, "Windows AI", "Disable Agent Connectors", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgentConnectors", 1, 0, "Windows AI", "Disable Agent Connectors", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgentWorkspaces", 1, 0, "Windows AI", "Disable Agent Workspaces", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgentWorkspaces", 1, 0, "Windows AI", "Disable Agent Workspaces", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgenticSearch", 1, 0, "Windows AI", "Disable Settings agentic search", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, 0, "Windows AI", "Disable AI Data Analysis", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, 0, "Windows AI", "Disable AI Data Analysis", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableClickToDo", 1, 0, "Windows AI", "Disable Click To Do", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableClickToDo", 1, 0, "Windows AI", "Disable Click To Do", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableSettingsAgent", 1, 0, "Windows AI", "Disable Settings Agent", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableSettingsAgent", 1, 0, "Windows AI", "Disable Settings Agent", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableRemoteAgentConnectors", 1, 0, "Windows AI", "Disable Remote Agent Connectors", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableRemoteAgentConnectors", 1, 0, "Windows AI", "Disable Remote Agent Connectors", True, True),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "TurnOffSavingSnapshots", 1, 0, "Windows AI", "Turn Off Saving Snapshots (Recall)", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "TurnOffSavingSnapshots", 1, 0, "Windows AI", "Turn Off Saving Snapshots (Recall)", True, True)
      }
      lstAI.AddRange(lstPoliciesWindowsAI)

      Dim lstCopilot As New List(Of RegOption) From {
         New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\WindowsCopilot", "AllowCopilotRuntime", 0, 1, "Copilot", "Allow Copilot runtime", True, False),
         New RegOption(HKCU, "Software\Microsoft\Windows\Shell\Copilot", "IsUserEligible", 0, 1, "Copilot", "Is Copilot Available", True, False),
         New RegOption(HKCU, "Software\Microsoft\Windows\Shell\Copilot", "CopilotDisabledReason", "FeatureIsDisabled", "", "Copilot", "Copilot Disabled Reason (Feature Is Disabled)", True, False),
         New RegOption(HKCU, "Software\Microsoft\Windows\Shell\Copilot\BingChat", "IsUserEligible", 0, 1, "Copilot", "Bing Chat: Is User Eligible", True, False),
         New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, 0, "Copilot", "Disable Windows Copilot", True, True),
         New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, 0, "Copilot", "Disable Windows Copilot", True, True)
      }
      lstAI.AddRange(lstCopilot)

      If IsOffice16Installed() Then
         Dim lstOffice16 As New List(Of RegOption) From {
            New RegOption(HKCU, "Software\Microsoft\Office\16.0\Excel\Options", "EnableCopilot", 0, 1, "Microsoft Office", "Excel: Disable Copilot", True, False),
            New RegOption(HKCU, "Software\Microsoft\Office\16.0\Word\Options", "EnableCopilot", 0, 1, "Microsoft Office", "Word: Disable Copilot", True, False),
            New RegOption(HKCU, "Software\Microsoft\Office\16.0\OneNote\Options\Copilot", "CopilotEnabled", 0, 1, "Microsoft Office", "OneNote: Disable Copilot", True, False),
            New RegOption(HKCU, "Software\Microsoft\Office\16.0\OneNote\Options\Copilot", "CopilotNotebooksEnabled", 0, 1, "Microsoft Office", "OneNote: Disable Copilot Notebooks", True, False),
            New RegOption(HKCU, "Software\Microsoft\Office\16.0\OneNote\Options\Copilot", "CopilotSkittleEnabled", 0, 1, "Microsoft Office", "OneNote: Disable Copilot Skittle", True, False)
         }
         lstAI.AddRange(lstOffice16)
      End If

      lvAI.SetOptions(lstAI)
   End Sub

   '-----------------------------------------------------------------------------------------------
   Private Sub frmAI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      BuildItems()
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
