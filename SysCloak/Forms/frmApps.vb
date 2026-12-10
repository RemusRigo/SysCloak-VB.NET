'--------------------------------------------------------------------------------------------------
' SysCloak: frmApps.vb: Apps privacy
'    © 2026 Remus Rigo
'       v1.2.20261208
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

Public Class frmApps

   Private Const Edge As String = "Software\Policies\Microsoft\Edge"

   ' New RegOption(hive, key, valueName, cloakValue, defaultValue, group, item, isChecked, requiresAdminPrivileges)
   Private ReadOnly options As New List(Of RegOption) From {
      New RegOption(Registry.LocalMachine, Edge, "AlternateErrorPagesEnabled", 0, 1, "Microsoft Edge", "Alternate Error Pages Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "ComposeInlineEnabled", 0, 1, "Microsoft Edge", "Compose Inline Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "CopilotCDPPageContext", 0, 1, "Microsoft Edge", "Copilot CDP Page Context", True, True),
      New RegOption(Registry.LocalMachine, Edge, "CopilotPageContext", 0, 1, "Microsoft Edge", "Copilot Page Context", True, True),
      New RegOption(Registry.LocalMachine, Edge, "EdgeEntraCopilotPageContext", 0, 1, "Microsoft Edge", "Edge Entra Copilot Page Context", True, True),
      New RegOption(Registry.LocalMachine, Edge, "EdgeHistoryAISearchEnabled", 0, 1, "Microsoft Edge", "Edge History AI Search Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "GenAILocalFoundationalModelSettings", 1, 0, "Microsoft Edge", "GenAI Local Foundational Model Settings", True, True),
      New RegOption(Registry.LocalMachine, Edge, "HubsSidebarEnabled", 0, 1, "Microsoft Edge", "Hubs Sidebar Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "NewTabPageBingChatEnabled", 0, 1, "Microsoft Edge", "New TabPage Bing Chat Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "NewTabPageHideDefaultTopSites", 1, 0, "Microsoft Edge", "New TabPage Hide Default Top Sites", True, True),
      New RegOption(Registry.LocalMachine, Edge, "ShowAcrobatSubscriptionButton", 0, 1, "Microsoft Edge", "Show Acrobat Subscription Button", True, True),
      New RegOption(Registry.LocalMachine, Edge, "ShowRecommendationsEnabled", 0, 1, "Microsoft Edge", "Show Recommendations Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "SpotlightExperiencesAndRecommendationsEnabled", 0, 1, "Microsoft Edge", "Spotlight Experiences And Recommendations Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "TabServicesEnabled", 0, 1, "Microsoft Edge", "Tab Services Enabled", True, True),
      New RegOption(Registry.LocalMachine, Edge, "UserFeedbackAllowed", 0, 1, "Microsoft Edge", "User Feedback Allowed", True, True),
      New RegOption(Registry.LocalMachine, Edge, "WalletDonationEnabled", 0, 1, "Microsoft Edge", "Wallet Donation Enabled", True, True)
   }

   Private ReadOnly log As New Logger(appName)

   Private Sub frmApps_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lvApps.SetOptions(options)
   End Sub

   Private Sub btnAppsRun_Click(sender As Object, e As EventArgs) Handles btnAppsRun.Click
      btnAppsRun.Enabled = False
      Try
         Dim failed As Integer = RunOptions(lvApps, pbActions, log)
         If failed > 0 Then
            MessageBox.Show($"{failed} option(s) could not be applied. See the log for details.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         End If
      Finally
         btnAppsRun.Enabled = True
      End Try
   End Sub

End Class
