'--------------------------------------------------------------------------------------------------
' ctrlOptionList: themed, owner-drawn list of RegOption rows grouped by RegOption.Group
'    Each row: [x] option text ............ [x] Restore default
'    © 2026 Remus Rigo
'       v1.1.20261211
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports SysCloak.API

Public Class ctrlOptionList
   Inherits Panel

   Private Const GroupHeight As Integer = 34
   Private Const RowHeight As Integer = 30
   Private Const PadX As Integer = 12
   Private Const CheckSize As Integer = 16
   Private Const TextGap As Integer = 10

   Private Class Row
      Public Header As String      ' group row when set
      Public Opt As RegOption      ' option row when set
      Public Top As Integer
      Public Height As Integer
   End Class

   Private ReadOnly rows As New List(Of Row)
   Private ReadOnly allOptions As New List(Of RegOption)
   Private filterText As String = ""
   Private hoverIndex As Integer = -1
   Private focusIndex As Integer = -1
   Private restoreX As Integer = 300
   Private groupFont As Font

   ''' <summary>Caption of the second checkbox.</summary>
   <DefaultValue("Restore default")>
   Public Property RestoreText As String = "Restore default"

   ''' <summary>Raised when any checkbox changes (click, keyboard, context menu) and when the options are replaced.</summary>
   Public Event CheckedChanged As EventHandler

   Public Sub New()
      SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
      AutoScroll = True
      TabStop = True
      groupFont = New Font(Font, FontStyle.Bold)
      BuildContextMenu()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Data

   ''' <summary>Show the options, grouped in first-seen order; admin-only options are hidden when not elevated.</summary>
   Public Sub SetOptions(options As IEnumerable(Of RegOption))
      Dim isElevated As Boolean = IsAppElevated()
      allOptions.Clear()
      allOptions.AddRange(options.Where(Function(o) isElevated OrElse Not o.RequiresAdminPrivileges))
      BuildRows()
      UpdateRestoreColumn()
      OnCheckedChanged()
   End Sub

   ''' <summary>
   ''' Show only the options whose text or group contains this text (case-insensitive); empty shows all.
   ''' Hidden options keep their checkbox state and are still returned by CheckedOptions.
   ''' </summary>
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property Filter As String
      Get
         Return filterText
      End Get
      Set(value As String)
         value = If(value, "").Trim()
         If value = filterText Then Return
         filterText = value
         AutoScrollPosition = Point.Empty
         BuildRows()
      End Set
   End Property

   ''' <summary>Number of options (admin-only options excluded when not elevated), regardless of the filter.</summary>
   Public ReadOnly Property TotalCount As Integer
      Get
         Return allOptions.Count
      End Get
   End Property

   ''' <summary>Number of checked options, regardless of the filter.</summary>
   Public ReadOnly Property CheckedCount As Integer
      Get
         Return allOptions.Where(Function(o) o.Checked).Count()
      End Get
   End Property

   Private Function MatchesFilter(opt As RegOption) As Boolean
      If filterText.Length = 0 Then Return True
      Return opt.Text.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
             opt.Group.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0
   End Function

   Private Sub BuildRows()
      Dim visible As List(Of RegOption) = allOptions.Where(AddressOf MatchesFilter).ToList()

      rows.Clear()
      Dim y As Integer = 4
      For Each groupName As String In visible.Select(Function(o) o.Group).Distinct()
         rows.Add(New Row With {.Header = groupName, .Top = y, .Height = GroupHeight})
         y += GroupHeight
         For Each opt As RegOption In visible.Where(Function(o) o.Group = groupName)
            rows.Add(New Row With {.Opt = opt, .Top = y, .Height = RowHeight})
            y += RowHeight
         Next
      Next

      AutoScrollMinSize = New Size(0, y + 8)
      hoverIndex = -1
      focusIndex = -1
      Invalidate()
   End Sub

   ''' <summary>Checked options, in group order, including those hidden by the filter.</summary>
   Public Function CheckedOptions() As List(Of RegOption)
      Return allOptions.Select(Function(o) o.Group).Distinct().
                        SelectMany(Function(grp) allOptions.Where(Function(o) o.Group = grp AndAlso o.Checked)).ToList()
   End Function

   Protected Overridable Sub OnCheckedChanged()
      RaiseEvent CheckedChanged(Me, EventArgs.Empty)
   End Sub

   ''' <summary>Set the row checkboxes and/or the "Restore default" checkboxes of every visible (filtered) option.</summary>
   Public Sub SetAll(Optional checked As Boolean? = Nothing, Optional restoreDefault As Boolean? = Nothing)
      For Each r As Row In rows
         If r.Opt Is Nothing Then Continue For
         If checked.HasValue Then r.Opt.Checked = checked.Value
         If restoreDefault.HasValue Then r.Opt.RestoreDefault = restoreDefault.Value
      Next
      Invalidate()
      OnCheckedChanged()
   End Sub

   Private Sub BuildContextMenu()
      Dim menu As New ContextMenuStrip()
      menu.Items.Add("Check all", Nothing, Sub() SetAll(True, True))
      menu.Items.Add("Uncheck all", Nothing, Sub() SetAll(False, False))
      menu.Items.Add(New ToolStripSeparator())
      menu.Items.Add("Check all options", Nothing, Sub() SetAll(checked:=True))
      menu.Items.Add("Uncheck all options", Nothing, Sub() SetAll(checked:=False))
      menu.Items.Add(New ToolStripSeparator())
      menu.Items.Add("Check all defaults", Nothing, Sub() SetAll(restoreDefault:=True))
      menu.Items.Add("Uncheck all defaults", Nothing, Sub() SetAll(restoreDefault:=False))
      ContextMenuStrip = menu
   End Sub

   ''' <summary>Apply the current theme: colors, scrollbar style, menu renderer.</summary>
   Public Sub ApplyThemeColors(renderer As ToolStripRenderer)
      BackColor = CurrentTheme.Card
      If IsHandleCreated Then SetWindowTheme(Handle, If(CurrentTheme.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
      If ContextMenuStrip IsNot Nothing Then ContextMenuStrip.Renderer = renderer
      Invalidate()
   End Sub

   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      SetWindowTheme(Handle, If(CurrentTheme.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Layout

   Private Sub UpdateRestoreColumn()
      Dim widest As Integer = 0
      For Each opt As RegOption In allOptions ' all options, so the column does not move while filtering
         widest = Math.Max(widest, TextRenderer.MeasureText(opt.Text, Font).Width)
      Next
      restoreX = PadX + CheckSize + TextGap + widest + 32
   End Sub

   Private Function RowAt(p As Point) As Integer
      Dim y As Integer = p.Y - AutoScrollPosition.Y
      For i As Integer = 0 To rows.Count - 1
         If y >= rows(i).Top AndAlso y < rows(i).Top + rows(i).Height Then Return i
      Next
      Return -1
   End Function

   Private Sub ScrollIntoView(index As Integer)
      Dim r As Row = rows(index)
      Dim viewTop As Integer = -AutoScrollPosition.Y
      If r.Top < viewTop Then
         AutoScrollPosition = New Point(0, If(index > 0 AndAlso rows(index - 1).Header IsNot Nothing, rows(index - 1).Top, r.Top))
      ElseIf r.Top + r.Height > viewTop + ClientSize.Height Then
         AutoScrollPosition = New Point(0, r.Top + r.Height - ClientSize.Height + 4)
      End If
      Invalidate()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Painting

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(t.Card)
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim dy As Integer = AutoScrollPosition.Y
      Dim width As Integer = ClientSize.Width

      If rows.Count = 0 AndAlso filterText.Length > 0 Then
         TextRenderer.DrawText(g, $"No options match ""{filterText}""", Font, New Rectangle(PadX, 12, width - PadX * 2, RowHeight), t.TextSecondary,
                               TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
         Return
      End If

      For i As Integer = 0 To rows.Count - 1
         Dim r As Row = rows(i)
         Dim top As Integer = r.Top + dy
         If top + r.Height < e.ClipRectangle.Top OrElse top > e.ClipRectangle.Bottom Then Continue For

         If r.Header IsNot Nothing Then
            TextRenderer.DrawText(g, r.Header, groupFont, New Rectangle(PadX, top + 8, width - PadX * 2, r.Height - 8), t.Text,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
            Continue For
         End If

         Dim rowRect As New RectangleF(4, top + 1, width - 9, r.Height - 2)
         If i = hoverIndex Then FillRounded(g, t.Selected, rowRect, 4)
         If i = focusIndex AndAlso Focused AndAlso ShowFocusCues Then
            Using path As GraphicsPath = RoundedRect(rowRect, 4), pen As New Pen(t.TextSecondary)
               g.DrawPath(pen, path)
            End Using
         End If

         Dim cbY As Integer = top + (r.Height - CheckSize) \ 2
         Dim textFlags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis

         DrawCheckBox(g, New Rectangle(PadX, cbY, CheckSize, CheckSize), r.Opt.Checked)
         Dim textX As Integer = PadX + CheckSize + TextGap
         TextRenderer.DrawText(g, r.Opt.Text, Font, New Rectangle(textX, top, Math.Max(0, restoreX - textX - 16), r.Height), t.Text, textFlags)

         DrawCheckBox(g, New Rectangle(restoreX, cbY, CheckSize, CheckSize), r.Opt.RestoreDefault)
         Dim restoreTextX As Integer = restoreX + CheckSize + TextGap
         TextRenderer.DrawText(g, RestoreText, Font, New Rectangle(restoreTextX, top, Math.Max(0, width - restoreTextX - 8), r.Height), t.TextSecondary, textFlags)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Mouse and keyboard

   Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
      Dim i As Integer = RowAt(e.Location)
      If i >= 0 AndAlso rows(i).Opt Is Nothing Then i = -1
      If i <> hoverIndex Then
         hoverIndex = i
         Invalidate()
      End If
      Cursor = If(i >= 0, Cursors.Hand, Cursors.Default)
      MyBase.OnMouseMove(e)
   End Sub

   Protected Overrides Sub OnMouseLeave(e As EventArgs)
      hoverIndex = -1
      Invalidate()
      MyBase.OnMouseLeave(e)
   End Sub

   Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
      Focus()
      If e.Button = MouseButtons.Left Then
         Dim i As Integer = RowAt(e.Location)
         If i >= 0 AndAlso rows(i).Opt IsNot Nothing Then
            focusIndex = i
            Dim opt As RegOption = rows(i).Opt
            If e.X >= restoreX - TextGap Then
               opt.RestoreDefault = Not opt.RestoreDefault ' "Restore default" checkbox or its caption
            Else
               opt.Checked = Not opt.Checked                ' option checkbox or its text
            End If
            Invalidate()
            OnCheckedChanged()
         End If
      End If
      MyBase.OnMouseDown(e)
   End Sub

   Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
      Select Case keyData
         Case Keys.Up, Keys.Down, Keys.Home, Keys.End : Return True
      End Select
      Return MyBase.IsInputKey(keyData)
   End Function

   Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
      Select Case e.KeyCode
         Case Keys.Down : MoveFocus(+1, focusIndex)
         Case Keys.Up : MoveFocus(-1, focusIndex)
         Case Keys.Home : MoveFocus(+1, -1)
         Case Keys.End : MoveFocus(-1, rows.Count)
         Case Keys.Space ' Space: option, Shift+Space: "Restore default"
            If focusIndex >= 0 Then
               Dim opt As RegOption = rows(focusIndex).Opt
               If e.Shift Then opt.RestoreDefault = Not opt.RestoreDefault Else opt.Checked = Not opt.Checked
               Invalidate()
               OnCheckedChanged()
               e.Handled = True
            End If
      End Select
      MyBase.OnKeyDown(e)
   End Sub

   Private Sub MoveFocus(direction As Integer, fromIndex As Integer)
      Dim i As Integer = fromIndex + direction
      While i >= 0 AndAlso i < rows.Count
         If rows(i).Opt IsNot Nothing Then
            focusIndex = i
            ScrollIntoView(i)
            Exit Sub
         End If
         i += direction
      End While
   End Sub

   Protected Overrides Sub OnGotFocus(e As EventArgs)
      If focusIndex < 0 Then MoveFocus(+1, -1)
      Invalidate()
      MyBase.OnGotFocus(e)
   End Sub

   Protected Overrides Sub OnLostFocus(e As EventArgs)
      Invalidate()
      MyBase.OnLostFocus(e)
   End Sub

   Protected Overrides Sub OnScroll(se As ScrollEventArgs)
      MyBase.OnScroll(se)
      Invalidate()
   End Sub

   Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
      MyBase.OnMouseWheel(e)
      Invalidate()
   End Sub

   Protected Overrides Sub OnFontChanged(e As EventArgs)
      groupFont?.Dispose()
      groupFont = New Font(Font, FontStyle.Bold)
      UpdateRestoreColumn()
      MyBase.OnFontChanged(e)
   End Sub

   Protected Overrides Sub Dispose(disposing As Boolean)
      If disposing Then
         groupFont?.Dispose()
         ContextMenuStrip?.Dispose()
      End If
      MyBase.Dispose(disposing)
   End Sub

End Class
