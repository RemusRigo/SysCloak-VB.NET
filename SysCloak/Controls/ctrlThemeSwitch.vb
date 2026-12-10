'--------------------------------------------------------------------------------------------------
' ctrlThemeSwitch: light/dark theme icon button; shows the theme it switches to (sun or moon)
'    © 2026 Remus Rigo
'       v1.1.20261208
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

<DefaultEvent("CheckedChanged")>
Public Class ctrlThemeSwitch
   Inherits Control

   Private Const GlyphSun As Char = ChrW(&HE706)
   Private Const GlyphMoon As Char = ChrW(&HE708)

   Private _checked As Boolean
   Private hover As Boolean
   Private ReadOnly tip As New ToolTip()

   Public Event CheckedChanged As EventHandler

   ''' <summary>True = dark theme.</summary>
   <DefaultValue(False)>
   Public Property Checked As Boolean
      Get
         Return _checked
      End Get
      Set(value As Boolean)
         If _checked = value Then Exit Property
         _checked = value
         UpdateText()
         Invalidate()
         RaiseEvent CheckedChanged(Me, EventArgs.Empty)
      End Set
   End Property

   Public Sub New()
      SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw Or ControlStyles.Selectable Or ControlStyles.StandardClick, True)
      TabStop = True
      Cursor = Cursors.Hand
      AccessibleRole = AccessibleRole.PushButton
      UpdateText()
   End Sub

   Protected Overrides ReadOnly Property DefaultSize As Size
      Get
         Return New Size(32, 32)
      End Get
   End Property

   Private Sub UpdateText()
      Dim txt As String = If(_checked, "Switch to light theme", "Switch to dark theme")
      AccessibleName = txt
      tip.SetToolTip(Me, txt)
   End Sub

   Protected Overrides Sub OnClick(e As EventArgs)
      Checked = Not Checked
      MyBase.OnClick(e)
   End Sub

   Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
      If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then Checked = Not Checked
      MyBase.OnKeyUp(e)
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

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      Invalidate()
      MyBase.OnGotFocus(e)
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      Invalidate()
      MyBase.OnLostFocus(e)
   End Sub

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Card))
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim r As New RectangleF(0, 0, Width - 1, Height - 1)
      If hover Then FillRounded(g, t.Selected, r, 6)

      If Focused AndAlso ShowFocusCues Then
         Using path As GraphicsPath = RoundedRect(New RectangleF(0.5F, 0.5F, Width - 2, Height - 2), 6), pen As New Pen(t.Text)
            g.DrawPath(pen, path)
         End Using
      End If

      TextRenderer.DrawText(g, If(_checked, GlyphSun, GlyphMoon), GlyphFont(12), ClientRectangle,
                            If(hover, t.Text, t.TextSecondary),
                            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then tip.Dispose()
      MyBase.Dispose(disposing)
   End Sub

End Class
