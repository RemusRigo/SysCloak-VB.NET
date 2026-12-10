'--------------------------------------------------------------------------------------------------
' ADVAPI32.dll: process token information
'    © 2026 Remus Rigo
'       v1.0 2026-12-08
'--------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Namespace API
   Module advapi32

      Friend Const TokenElevationType As Integer = 18

      ' TOKEN_ELEVATION_TYPE
      Friend Const TokenElevationTypeDefault As Integer = 1 ' UAC off, or a standard user
      Friend Const TokenElevationTypeFull As Integer = 2    ' admin, elevated
      Friend Const TokenElevationTypeLimited As Integer = 3 ' admin, not elevated (filtered token)

      <DllImport("advapi32.dll", SetLastError:=True)>
      Friend Function GetTokenInformation(tokenHandle As IntPtr, tokenInformationClass As Integer, ByRef tokenInformation As Integer,
                                          tokenInformationLength As Integer, ByRef returnLength As Integer) As Boolean
      End Function

   End Module
End Namespace
