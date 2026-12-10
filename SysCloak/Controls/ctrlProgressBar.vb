'--------------------------------------------------------------------------------------------------
' ctrlProgressBar: thin rounded progress bar colored by the current theme
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D

''' <summary>A ProgressBar drawn with the theme colors. Call Refresh() after changing Value to repaint at once.</summary>
Public Class ctrlProgressBar
   Inherits ProgressBar

   Private Const BarHeight As Integer = 6

   Public Sub New()
      SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Background))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim y As Single = (Height - BarHeight) / 2.0F
      FillRounded(g, t.Track, New RectangleF(0, y, Width - 1, BarHeight), BarHeight / 2.0F)

      Dim range As Integer = Maximum - Minimum
      If range > 0 AndAlso Value > Minimum Then
         Dim w As Single = CSng((Width - 1) * (Value - Minimum) / range)
         FillRounded(g, t.Accent, New RectangleF(0, y, Math.Max(w, BarHeight), BarHeight), BarHeight / 2.0F)
      End If
   End Sub

End Class
