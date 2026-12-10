'--------------------------------------------------------------------------------------------------
' ctrlSearchBox: TextBox that shows a search glyph and placeholder text while it is empty
'    Works on .NET Framework 4.8 too (no TextBox.PlaceholderText there).
'    © 2026 Remus Rigo
'       v1.0.20261211
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports SysCloak.API

Public Class ctrlSearchBox
   Inherits TextBox

   Private Const GlyphGap As Integer = 6
   Private _placeholder As String = "Search"

   ''' <summary>Text shown after the search glyph while the box is empty.</summary>
   <DefaultValue("Search"), Category("Appearance")>
   Public Property Placeholder As String
      Get
         Return _placeholder
      End Get
      Set(value As String)
         _placeholder = If(value, "")
         Invalidate()
      End Set
   End Property

   Protected Overrides Sub WndProc(ByRef m As Message)
      MyBase.WndProc(m)
      If m.Msg = WM_PAINT AndAlso TextLength = 0 Then DrawPlaceholder()
   End Sub

   Private Sub DrawPlaceholder()
      Dim color As Color = Blend(ForeColor, BackColor, 0.5)
      Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or
                                     TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
      Dim glyphFont As Font = libTheme.GlyphFont(Font.SizeInPoints)
      Dim glyph As String = Glyphs.Search
      Dim r As Rectangle = ClientRectangle
      r.X += 2
      r.Width -= 2

      Using g As Graphics = CreateGraphics()
         Dim glyphWidth As Integer = TextRenderer.MeasureText(g, glyph, glyphFont, r.Size, flags).Width
         TextRenderer.DrawText(g, glyph, glyphFont, New Rectangle(r.X, r.Y, glyphWidth, r.Height), color, BackColor, flags)
         Dim textX As Integer = r.X + glyphWidth + GlyphGap
         TextRenderer.DrawText(g, _placeholder, Font, New Rectangle(textX, r.Y, Math.Max(0, r.Right - textX), r.Height), color, BackColor, flags)
      End Using
   End Sub

   ' The edit control redraws typed text without a full WM_PAINT: repaint so the placeholder appears/disappears cleanly
   Protected Overrides Sub OnTextChanged(e As EventArgs)
      MyBase.OnTextChanged(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      MyBase.OnGotFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      MyBase.OnLostFocus(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnFontChanged(e As EventArgs)
      MyBase.OnFontChanged(e)
      Invalidate()
   End Sub

End Class
