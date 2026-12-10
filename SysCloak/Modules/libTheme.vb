'--------------------------------------------------------------------------------------------------
' libTheme: current theme (saved in HKCU\Software\Remus RIGO\SysCloak-VB.NET), applying it to forms, drawing helpers
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D
Imports Microsoft.Win32
Imports SysCloak.API

Public Module libTheme

   Private Const SettingsKey As String = appRegKey
   Private Const SettingsValue As String = "Theme"
   Private Const PersonalizeKey As String = "Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"

   ''' <summary>Control.Tag values that pick a theme role for panels and labels.</summary>
   Public Const TagNavigation As String = "nav"
   Public Const TagSecondary As String = "secondary"

   Private _current As Theme
   Private ReadOnly glyphFonts As New Dictionary(Of Single, Font)
   Private ReadOnly toolStripRenderer As New ThemedToolStripRenderer()

   Public Event ThemeChanged As EventHandler

   '-----------------------------------------------------------------------------------------------
   ' Current theme: the saved choice, else the Windows app theme
   Public ReadOnly Property CurrentTheme As Theme
      Get
         If _current Is Nothing Then _current = LoadTheme()
         Return _current
      End Get
   End Property

   Private Function LoadTheme() As Theme
      Select Case RegReadSZ(Registry.CurrentUser, SettingsKey, SettingsValue)
         Case Theme.Dark.Name : Return Theme.Dark
         Case Theme.Light.Name : Return Theme.Light
      End Select

      If RegValueExists(Registry.CurrentUser, PersonalizeKey, "AppsUseLightTheme") AndAlso
         RegReadDWord(Registry.CurrentUser, PersonalizeKey, "AppsUseLightTheme") = 0 Then
         Return Theme.Dark
      End If
      Return Theme.Light
   End Function

   Public Sub SetTheme(newTheme As Theme)
      If newTheme Is _current Then Exit Sub
      _current = newTheme
      RegWriteSZ(Registry.CurrentUser, SettingsKey, SettingsValue, newTheme.Name)
      RaiseEvent ThemeChanged(Nothing, EventArgs.Empty)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Apply the current theme to a control and all its children
   Public Sub ApplyTheme(root As Control)
      Dim t As Theme = CurrentTheme

      Select Case True
         Case TypeOf root Is Form
            Dim frm As Form = DirectCast(root, Form)
            frm.BackColor = t.Background
            frm.ForeColor = t.Text
            If frm.TopLevel AndAlso frm.IsHandleCreated Then SetTitleBar(frm, t)

         Case TypeOf root Is ctrlCard
            root.BackColor = t.Card ' labels on the card inherit it
            root.ForeColor = t.Text
            root.Invalidate()

         Case TypeOf root Is ctrlNavButton, TypeOf root Is ctrlButton, TypeOf root Is ctrlProgressBar, TypeOf root Is ctrlThemeSwitch
            root.Invalidate() ' these paint themselves from CurrentTheme

         Case TypeOf root Is ctrlOptionList
            DirectCast(root, ctrlOptionList).ApplyThemeColors(toolStripRenderer)

         Case TypeOf root Is ListView
            Dim lv As ListView = DirectCast(root, ListView)
            lv.BackColor = t.Card
            lv.ForeColor = t.Text
            lv.BorderStyle = BorderStyle.None
            SetWindowTheme(lv.Handle, If(t.IsDark, "DarkMode_ItemsView", "ItemsView"), Nothing) ' readable group headers, dark scrollbars
            If lv.ContextMenuStrip IsNot Nothing Then lv.ContextMenuStrip.Renderer = toolStripRenderer
            lv.Invalidate()

         Case TypeOf root Is Button
            Dim btn As Button = DirectCast(root, Button)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Blend(t.Accent, t.Background, 0.85)
            btn.FlatAppearance.MouseDownBackColor = Blend(t.Accent, t.Background, 0.7)
            btn.BackColor = t.Accent
            btn.ForeColor = t.AccentText
            btn.Cursor = Cursors.Hand

         Case TypeOf root Is ToolStrip
            Dim ts As ToolStrip = DirectCast(root, ToolStrip)
            ts.Renderer = toolStripRenderer
            ts.BackColor = t.Navigation
            ts.ForeColor = t.Text

         Case TypeOf root Is Label
            root.ForeColor = If(TagSecondary.Equals(root.Tag), t.TextSecondary, t.Text)

         Case TypeOf root Is Panel
            If TagNavigation.Equals(root.Tag) Then root.BackColor = t.Navigation
      End Select

      For Each child As Control In root.Controls
         ApplyTheme(child)
      Next
   End Sub

   Private Sub SetTitleBar(frm As Form, t As Theme)
      Dim dark As Integer = If(t.IsDark, 1, 0)
      If DwmSetWindowAttribute(frm.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, dark, 4) <> 0 Then
         DwmSetWindowAttribute(frm.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, dark, 4)
      End If

      Dim caption As Integer = ColorTranslator.ToWin32(t.Navigation)
      Dim text As Integer = ColorTranslator.ToWin32(t.Text)
      DwmSetWindowAttribute(frm.Handle, DWMWA_CAPTION_COLOR, caption, 4) ' ignored before Windows 11
      DwmSetWindowAttribute(frm.Handle, DWMWA_TEXT_COLOR, text, 4)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Drawing helpers

   ''' <summary>Segoe MDL2 Assets icon font (Windows 10 and 11), cached per size.</summary>
   Public Function GlyphFont(size As Single) As Font
      Dim f As Font = Nothing
      If Not glyphFonts.TryGetValue(size, f) Then
         f = New Font("Segoe MDL2 Assets", size, FontStyle.Regular, GraphicsUnit.Point)
         glyphFonts(size) = f
      End If
      Return f
   End Function

   Public Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
      Dim path As New GraphicsPath()
      Dim d As Single = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

   Public Sub FillRounded(g As Graphics, color As Color, r As RectangleF, radius As Single)
      Using path As GraphicsPath = RoundedRect(r, radius), brush As New SolidBrush(color)
         g.FillPath(brush, path)
      End Using
   End Sub

   ''' <summary>Mix two colors: amount 1 = all of a, 0 = all of b.</summary>
   Public Function Blend(a As Color, b As Color, amount As Double) As Color
      Return Color.FromArgb(CInt(a.R * amount + b.R * (1 - amount)),
                            CInt(a.G * amount + b.G * (1 - amount)),
                            CInt(a.B * amount + b.B * (1 - amount)))
   End Function

   ''' <summary>Themed checkbox: accent box with a check mark, or an outlined box.</summary>
   Public Sub DrawCheckBox(g As Graphics, r As Rectangle, checked As Boolean)
      Dim t As Theme = CurrentTheme
      Dim oldMode As SmoothingMode = g.SmoothingMode
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim box As New RectangleF(r.X + 0.5F, r.Y + 0.5F, r.Width - 1, r.Height - 1)
      Using path As GraphicsPath = RoundedRect(box, 3)
         If checked Then
            Using brush As New SolidBrush(t.Accent)
               g.FillPath(brush, path)
            End Using
            Using pen As New Pen(t.AccentText, 1.6F)
               pen.StartCap = LineCap.Round
               pen.EndCap = LineCap.Round
               pen.LineJoin = LineJoin.Round
               g.DrawLines(pen, {New PointF(r.X + r.Width * 0.24F, r.Y + r.Height * 0.52F),
                                 New PointF(r.X + r.Width * 0.43F, r.Y + r.Height * 0.7F),
                                 New PointF(r.X + r.Width * 0.76F, r.Y + r.Height * 0.32F)})
            End Using
         Else
            Using brush As New SolidBrush(t.Card), pen As New Pen(t.TextSecondary, 1)
               g.FillPath(brush, path)
               g.DrawPath(pen, path)
            End Using
         End If
      End Using

      g.SmoothingMode = oldMode
   End Sub

End Module
