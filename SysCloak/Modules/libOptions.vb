'--------------------------------------------------------------------------------------------------
' libOptions: run the checked RegOptions of a ctrlOptionList
'    © 2026 Remus Rigo
'       v1.1.20261208
'--------------------------------------------------------------------------------------------------

Public Module libOptions

   '-----------------------------------------------------------------------------------------------
   ' Apply every checked option, advancing the progress bar after each one. Returns the number of failures.
   Public Function RunOptions(list As ctrlOptionList, pb As ProgressBar, log As Logger) As Integer
      Dim options As List(Of RegOption) = list.CheckedOptions()
      Dim failed As Integer = 0

      pb.Minimum = 0
      pb.Maximum = Math.Max(options.Count, 1)
      pb.Value = 0
      pb.Refresh()

      For Each opt As RegOption In options
         Dim action As String = If(opt.RestoreDefault, "Restore default", "Cloak")

         If opt.Apply(opt.RestoreDefault) Then
            log.Msg.Info($"{action}: {opt}")
         Else
            failed += 1
            log.Msg.Error($"{action} failed: {opt}")
         End If

         pb.Value += 1
         pb.Refresh()
      Next

      Return failed
   End Function

End Module
