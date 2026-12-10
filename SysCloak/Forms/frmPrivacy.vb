'--------------------------------------------------------------------------------------------------
' SysCloak: frmPrivacy.vb: Windows privacy options
'    © 2026 Remus Rigo
'       v1.4.20261211
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

Public Class frmPrivacy

   ' New RegOption(hive, key, valueName, cloakValue, defaultValue, group, item, isChecked, requiresAdminPrivileges)
   Private ReadOnly lstPrivacy As New List(Of RegOption)
   Private ReadOnly log As New Logger(appName)
   Private HKCU As RegistryKey = Registry.CurrentUser
   Private HKLM As RegistryKey = Registry.LocalMachine

   Private ReadOnly lstBackgroundAccessApplications As New List(Of RegOption) From {
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe", "DisabledByUser", 1, 0, "Background Access Applications", "Disable Microsoft Office Hub background access", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe", "Disabled", 1, 0, "Background Access Applications", "Disable Microsoft Office Hub background access", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications\Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe", "SleepDisabled", 1, 0, "Background Access Applications", "Disable Microsoft Office Hub background access while sleeping", True, False)
   }

   Private ReadOnly lstCapabilityAccessManager As New List(Of RegOption) From {
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone\Microsoft.Copilot_8wekyb3d8bbwe", "Value", "Deny", "Allow", "Capability Access Manager", "Deny microphone access to Copilot", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone\Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe", "Value", "Deny", "Allow", "Capability Access Manager", "Deny microphone access to Microsoft Office Hub", True, False)
   }

   Private ReadOnly lstEdgeUI As New List(Of RegOption) From {
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\EdgeUI", "TurnOffBackstack", 1, 0, "Edge User Interface", "Turn Off Backstack", True, False),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\EdgeUI", "DisableRecentApps", 1, 0, "Edge User Interface", "Disable Recent Apps", True, False),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\EdgeUI", "DisableMFUTracking", 1, 0, "Edge User Interface", "Disable tracking of most-frequently-used (MFU) apps in the Start menu and File Explorer", True, False)
   }

   Private ReadOnly options As New List(Of RegOption) From {
      New RegOption(HKCU, "Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\SystemAppData\Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe\WebViewHostStartupId", "UserEnabledStartupOnce", 1, 0, "Microsoft Office", "Disable Microsoft Office Hub startup", True, False),
      New RegOption(HKCU, "Software\Microsoft\input\Settings", "InsightsEnabled", 0, 1, "Input", "Disable Insights", True, False),
      New RegOption(HKCU, "Software\Microsoft\InputPersonalization", "RestrictImplicitInkCollection", 1, 0, "Input", "Restrict implicit ink collection", True, False),
      New RegOption(HKCU, "Software\Microsoft\InputPersonalization", "RestrictImplicitTextCollection", 1, 0, "Input", "Restrict implicit text collection", True, False),
      New RegOption(HKCU, "Software\Microsoft\InputPersonalization\TrainedDataStore", "HarvestContacts", 0, 1, "Input", "Disable contact harvesting", True, False),
      New RegOption(HKCU, "Software\Microsoft\Speech_OneCore\Settings\VoiceActivation\UserPreferenceForAllApps", "AgentActivationEnabled", 0, 1, "Speech", "Allow voice activation for all apps", True, False),
      New RegOption(HKCU, "Software\Microsoft\VoiceAccess", "RunningState", 0, 1, "Voice Access", "Disable Voice Access", True, False),
      New RegOption(HKCU, "Software\Microsoft\VoiceAccess", "TextCorrection", 1, 0, "Voice Access", "Disable Text Correction", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\CPSS\Store\InkingAndTypingPersonalization", "Value", 0, 1, "Connected Platform System Services", "Disable Inking and Typing Personalization", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\SettingSync\WindowsSettingHandlers", "A9HomeContentEnabled", 0, 1, "Settings", "Disable A9 Home Content", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked", "{CB3B0003-8088-4EDE-8769-8B354AB2FF8C}", "Ask Copilot", "", "Copilot", "Block Shell Extensions", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\WindowsCopilot", "AllowCopilotRuntime", 0, 1, "Copilot", "Allow Copilot runtime", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\Shell\BrandedKey", "BrandedKeyChoiceType", "Search", "Search", "Branding Key", "Search", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\Shell\BrandedKey", "AppAumid", " ", " ", "Branding Key", "no default app", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows NT\CurrentVersion\AccessibilityTemp", "0", 0, 1, "Voice Access", "Disable Voice Access (Accessibility Temp)", True, False),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\LocationAndSensors", "DisableLocation", 1, 0, "Location And Sensors", "Disable Location", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\LocationAndSensors", "DisableLocationScripting", 1, 0, "Location And Sensors", "Disable Location Scripting", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\LocationAndSensors", "DisableSensors", 1, 0, "Location And Sensors", "Disable Sensors", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\LocationAndSensors", "DisableWindowsLocationProvider", 1, 0, "Location And Sensors", "Disable Windows Location Provider", True, True),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\systemAIModels", "Value", "Deny", "Allow", "System AI", "Deny system AI model access", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowCopilotButton", 0, 1, "Copilot", "Disable Copilot button on taskbar", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarCompanion", 0, 1, "Copilot", "Disable Copilot companion on taskbar", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\AutoInstalledPWAs", "CopilotPWAPreinstallRetryCount", 1, 0, "Copilot", "PWA Retry Count", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\AutoInstalledPWAs", "CopilotPWAPreinstallCompleted", 1, 0, "Copilot", "PWA Completed", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\AutoInstalledPWAs", "Microsoft.Copilot_8wekyb3d8bbwe", 1, 0, "Copilot", "PWA prevent package reinstall", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband\AuxilliaryPins", "CopilotPWAPin", 0, 1, "Taskbar", "Disable Copilot PWA pin", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband\AuxilliaryPins", "RecallPin", 0, 1, "Taskbar", "Disable Recall pin", True, False),
      New RegOption(HKCU, "Software\Microsoft\Windows\Shell\ClickToDo", "ShowCopilotButton", 1, 0, "Shell", "Disable Click To Do", True, False),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\CopilotKey", "SetCopilotHardwareKey", " ", " ", "Copilot", "Set Copilot hardware key", True, False),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1, 0, "Windows Search", "Disable Search Box Suggestions", True, False),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "AllowRecallEnablement", 0, 1, "Windows AI", "Allow Recall Enablement", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "AllowRecallExport", 0, 1, "Windows AI", "Allow export of Recall data", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAgenticSearch", 1, 0, "Windows AI", "Disable Settings agentic search", True, True),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, 0, "Windows AI", "Disable AI Data Analysis", True, False),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, 0, "Windows AI", "Disable AI Data Analysis", True, True),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableClickToDo", 1, 0, "Windows AI", "Disable Click To Do", True, False),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "DisableClickToDo", 1, 0, "Windows AI", "Disable Click To Do", True, True),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsAI", "TurnOffSavingSnapshots", 1, 0, "Windows AI", "Turn Off Saving Snapshots (Recall)", True, True),
      New RegOption(HKCU, "Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, 0, "Copilot", "Disable Windows Copilot", True, False),
      New RegOption(HKLM, "Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, 0, "Copilot", "Disable Windows Copilot", True, True)
   }

   Private Sub frmPrivacy_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lstPrivacy.AddRange(lstBackgroundAccessApplications)
      lstPrivacy.AddRange(lstCapabilityAccessManager)
      lstPrivacy.AddRange(lstEdgeUI)
      lstPrivacy.AddRange(options)

      lvPrivacy.SetOptions(lstPrivacy)
   End Sub

   Private Sub lvPrivacy_CheckedChanged(sender As Object, e As EventArgs) Handles lvPrivacy.CheckedChanged
      lblItems.Text = $"Selected {lvPrivacy.CheckedCount} items of {lvPrivacy.TotalCount} Total items"
   End Sub

   Private Sub txtBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles txtBoxSearch.TextChanged
      lvPrivacy.Filter = txtBoxSearch.Text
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
         Dim failed As Integer = RunOptions(lvPrivacy, pbActions, log)
         If failed > 0 Then
            MessageBox.Show($"{failed} option(s) could not be applied. See the log for details.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         End If
      Finally
         btnRun.Enabled = True
      End Try
   End Sub

End Class
