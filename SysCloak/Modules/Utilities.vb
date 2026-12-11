Imports Microsoft.Win32

Module Utilities

   Public Function IsOffice16Installed() As Boolean
      Using key As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Office\16.0")
         Return key IsNot Nothing
      End Using
   End Function

End Module
