'--------------------------------------------------------------------------------------------------
' ctrlButton: rounded accent button colored by the current theme
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class ctrlButton
   Inherits Button

   Private hover As Boolean
   Private pressed As Boolean

   <DefaultValue(6)>
   Public Property CornerRadius As Integer = 6

   Public Sub New()
      SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
      FlatStyle = FlatStyle.Flat
      FlatAppearance.BorderSize = 0
      Cursor = Cursors.Hand
   End Sub

   Protected Overrides Sub OnMouseEnter(e As EventArgs)
      hover = True
      Invalidate()
      MyBase.OnMouseEnter(e)
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      hover = False
      pressed = False
      Invalidate()
      MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      If e.Button = MouseButtons.Left Then pressed = True
      Invalidate()
      MyBase.OnMouseDown(e)
   End Sub

   Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
      pressed = False
      Invalidate()
      MyBase.OnMouseUp(e)
   End Sub

   Protected Overrides Sub OnEnabledChanged(e As EventArgs)
      Invalidate()
      MyBase.OnEnabledChanged(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Background))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim back As Color
      If Not Enabled Then
         back = t.Track
      ElseIf pressed Then
         back = Blend(t.Accent, t.Background, 0.75)
      ElseIf hover Then
         back = Blend(t.Accent, t.Background, 0.88)
      Else
         back = t.Accent
      End If

      Dim r As New RectangleF(0, 0, Width - 1, Height - 1)
      FillRounded(g, back, r, CornerRadius)

      If Focused AndAlso ShowFocusCues Then
         Using path As GraphicsPath = RoundedRect(RectangleF.Inflate(r, -2, -2), Math.Max(1, CornerRadius - 2)), pen As New Pen(t.AccentText)
            g.DrawPath(pen, path)
         End Using
      End If

      Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis
      If Not ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
      TextRenderer.DrawText(g, Text, Font, ClientRectangle, If(Enabled, t.AccentText, t.TextSecondary), flags)
   End Sub

End Class
