'--------------------------------------------------------------------------------------------------
' ctrlNavButton: navigation button with an icon, hover background and an accent marker when selected
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class ctrlNavButton
   Inherits Button

   Private _selected As Boolean
   Private _glyph As String = ""
   Private hover As Boolean

   ''' <summary>True for the page that is currently shown.</summary>
   <DefaultValue(False)>
   Public Property Selected As Boolean
      Get
         Return _selected
      End Get
      Set(value As Boolean)
         _selected = value
         Invalidate()
      End Set
   End Property

   ''' <summary>Icon: one character of the Segoe MDL2 Assets font, for example ChrW(&amp;HEA18) (shield).</summary>
   <DefaultValue("")>
   Public Property Glyph As String
      Get
         Return _glyph
      End Get
      Set(value As String)
         _glyph = If(value, "")
         Invalidate()
      End Set
   End Property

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
      Invalidate()
      MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Navigation))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim r As New RectangleF(0, 0, Width - 1, Height - 1)
      If _selected Then
         FillRounded(g, t.Selected, r, 6)
      ElseIf hover Then
         FillRounded(g, t.Hover, r, 6)
      End If

      If _selected Then FillRounded(g, t.Accent, New RectangleF(0, (Height - 16) / 2.0F, 3, 16), 1.5F)

      If Focused AndAlso ShowFocusCues Then
         Using path As GraphicsPath = RoundedRect(New RectangleF(0.5F, 0.5F, Width - 2, Height - 2), 6), pen As New Pen(t.Text)
            g.DrawPath(pen, path)
         End Using
      End If

      Dim fg As Color = If(Enabled, t.Text, t.TextSecondary)
      If _glyph <> "" Then
         TextRenderer.DrawText(g, _glyph, GlyphFont(12), New Rectangle(8, 0, 28, Height), fg,
                               TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
      End If

      Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis
      If Not ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
      TextRenderer.DrawText(g, Text, Font, New Rectangle(42, 0, Width - 46, Height), fg, flags)
   End Sub

End Class
