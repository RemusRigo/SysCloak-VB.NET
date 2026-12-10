'--------------------------------------------------------------------------------------------------
' RegOption: one registry-backed option shown in a ctrlOptionList
'    © 2026 Remus Rigo
'       v1.2.20261209
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

''' <summary>
''' A registry DWORD or REG_SZ option: "Cloak" writes CloakValue, "Restore default" writes DefaultValue.
''' The type of the values passed to the constructor picks the kind: Integer = DWORD, String = REG_SZ.
''' </summary>
Public Class RegOption

   ''' <summary>Row checkbox: the option is applied when Run is clicked.</summary>
   Public Property Checked As Boolean
   ''' <summary>"Restore default" checkbox: write DefaultValue instead of CloakValue.</summary>
   Public Property RestoreDefault As Boolean

   Public ReadOnly Property Group As String
   Public ReadOnly Property Text As String
   Public ReadOnly Property IsChecked As Boolean
   ''' <summary>True: the option is shown only when the app runs elevated (IsAppElevated).</summary>
   Public ReadOnly Property RequiresAdminPrivileges As Boolean
   ''' <summary>Registry.CurrentUser or Registry.LocalMachine.</summary>
   Public ReadOnly Property Hive As RegistryKey
   Public ReadOnly Property Key As String
   Public ReadOnly Property ValueName As String
   ''' <summary>RegistryValueKind.DWord or RegistryValueKind.String.</summary>
   Public ReadOnly Property ValueKind As RegistryValueKind
   ''' <summary>Integer for a DWORD option, String for a REG_SZ option.</summary>
   Public ReadOnly Property CloakValue As Object
   ''' <summary>Integer for a DWORD option, String for a REG_SZ option.</summary>
   Public ReadOnly Property DefaultValue As Object

   ''' <summary>DWORD option.</summary>
   Public Sub New(hive As RegistryKey, key As String, valueName As String, cloakValue As Integer, defaultValue As Integer,
                  group As String, text As String, isChecked As Boolean, requiresAdminPrivileges As Boolean)
      Me.New(hive, key, valueName, RegistryValueKind.DWord, cloakValue, defaultValue, group, text, isChecked, requiresAdminPrivileges)
   End Sub

   ''' <summary>REG_SZ option.</summary>
   Public Sub New(hive As RegistryKey, key As String, valueName As String, cloakValue As String, defaultValue As String,
                  group As String, text As String, isChecked As Boolean, requiresAdminPrivileges As Boolean)
      Me.New(hive, key, valueName, RegistryValueKind.String, cloakValue, defaultValue, group, text, isChecked, requiresAdminPrivileges)
   End Sub

   Private Sub New(hive As RegistryKey, key As String, valueName As String, valueKind As RegistryValueKind, cloakValue As Object, defaultValue As Object,
                   group As String, text As String, isChecked As Boolean, requiresAdminPrivileges As Boolean)
      Me.Group = group
      Me.Text = text
      Me.IsChecked = isChecked
      Me.RequiresAdminPrivileges = requiresAdminPrivileges
      Me.Hive = hive
      Me.Key = key
      Me.ValueName = valueName
      Me.ValueKind = valueKind
      Me.CloakValue = cloakValue
      Me.DefaultValue = defaultValue

      Me.Checked = isChecked
      Me.RestoreDefault = False
   End Sub

   ''' <summary>Writes CloakValue, or DefaultValue when restoreDefault is True. Returns False if the write failed.</summary>
   Public Function Apply(restoreDefault As Boolean) As Boolean
      Dim value As Object = If(restoreDefault, DefaultValue, CloakValue)
      Select Case ValueKind
         Case RegistryValueKind.String
            Return RegWriteSZ(Hive, Key, ValueName, CStr(value))
         Case Else
            Return RegWriteDWord(Hive, Key, ValueName, CInt(value))
      End Select
   End Function

   Public Overrides Function ToString() As String
      Return $"{Group}: {Text} [{Hive.Name}\{Key}\{ValueName}]"
   End Function

End Class
