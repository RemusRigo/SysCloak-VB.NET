'--------------------------------------------------------------------------------------------------
' ctrlCard: rounded panel with a border, colored by the current theme
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class ctrlCard
   Inherits Panel

   <DefaultValue(8)>
   Public Property CornerRadius As Integer = 8

   Public Sub New()
      SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
               ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
   End Sub

   Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      e.Graphics.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Navigation)) ' corners show the parent
      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

      Dim r As New RectangleF(0.5F, 0.5F, Width - 1, Height - 1)
      Using path As GraphicsPath = RoundedRect(r, CornerRadius), brush As New SolidBrush(t.Card), pen As New Pen(t.CardBorder)
         e.Graphics.FillPath(brush, path)
         e.Graphics.DrawPath(pen, path)
      End Using
   End Sub

End Class
