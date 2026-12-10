'--------------------------------------------------------------------------------------------------
' AppData - A module for storing application data
'    © 2026 Remus Rigo
'       v1.0.20260826
'--------------------------------------------------------------------------------------------------

Module AppData

   Public Const appName As String = "SysCloak"
   Public Const appVersion As String = "v2.0"
   Public Const appBuild As String = "20260905"
   Public Const appAuthor As String = "Remus Rigo"
   Public Const appLink As String = "© 2026 " & appAuthor
   Public Const appTitle As String = appAuthor & " " & appName & " " & appVersion & "." & appBuild

   Public Const appRegKey As String = "Software\Remus RIGO\SysCloak-VB.NET"

   '-----------------------------------------------------------------------------------------------
   ' LoadEmbeddedImage: load an image embedded with a LogicalName in SysCloak.vbproj (no .resx).
   ' Returns Nothing if the resource is missing.
   Public Function LoadEmbeddedImage(name As String) As Image
      Using res = GetType(AppData).Assembly.GetManifestResourceStream(name)
         If res Is Nothing Then Return Nothing
         Using img = Image.FromStream(res)
            Return New Bitmap(img)
         End Using
      End Using
   End Function

End Module
