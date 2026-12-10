'--------------------------------------------------------------------------------------------------
' libRights - User rights functions
'    © 2026 Remus Rigo
'       v1.1 2026-12-08
'--------------------------------------------------------------------------------------------------

Imports System.Security.Principal
Imports SysCloak.API

Public Module libRights

   '-----------------------------------------------------------------------------------------------
   ' Check if app is running with administrative privileges
   Public Function IsAppElevated() As Boolean
      Dim identity As WindowsIdentity = WindowsIdentity.GetCurrent()
      Dim principal As New WindowsPrincipal(identity)

      Return principal.IsInRole(WindowsBuiltInRole.Administrator)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Check if the user is an administrator, even when the app is not elevated (UAC filtered token)
   Public Function IsUserAdmin() As Boolean
      If IsAppElevated() Then Return True

      Using identity As WindowsIdentity = WindowsIdentity.GetCurrent()
         Dim elevationType As Integer = 0
         Dim size As Integer = 0
         If GetTokenInformation(identity.Token, TokenElevationType, elevationType, 4, size) Then
            Return elevationType = TokenElevationTypeLimited
         End If
      End Using
      Return False
   End Function

End Module
