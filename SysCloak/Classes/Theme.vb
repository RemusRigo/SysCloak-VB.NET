'--------------------------------------------------------------------------------------------------
' Theme: light and dark color palettes, and the ToolStrip renderer that uses them
'    © 2026 Remus Rigo
'       v1.0.20261208
'--------------------------------------------------------------------------------------------------

Public Class Theme

   Public ReadOnly Property Name As String
   Public ReadOnly Property IsDark As Boolean

   Public Property Navigation As Color       ' left navigation pane, status bar, title bar
   Public Property Background As Color       ' content area behind the pages
   Public Property Card As Color             ' cards, list views, menus
   Public Property CardBorder As Color
   Public Property Text As Color
   Public Property TextSecondary As Color
   Public Property Accent As Color
   Public Property AccentText As Color       ' text on an Accent background
   Public Property Hover As Color
   Public Property Selected As Color
   Public Property Track As Color            ' progress bar track, switch "off" track

   Private Sub New(name As String, isDark As Boolean)
      Me.Name = name
      Me.IsDark = isDark
   End Sub

   Public Shared ReadOnly Light As New Theme("Light", False) With {
      .Navigation = Color.FromArgb(235, 235, 235),
      .Background = Color.FromArgb(240, 240, 240),
      .Card = Color.FromArgb(255, 255, 255),
      .CardBorder = Color.FromArgb(224, 224, 224),
      .Text = Color.FromArgb(26, 26, 26),
      .TextSecondary = Color.FromArgb(95, 95, 95),
      .Accent = Color.FromArgb(0, 103, 192),
      .AccentText = Color.White,
      .Hover = Color.FromArgb(226, 226, 226),
      .Selected = Color.FromArgb(221, 221, 221),
      .Track = Color.FromArgb(204, 204, 204)
   }

   Public Shared ReadOnly Dark As New Theme("Dark", True) With {
      .Navigation = Color.FromArgb(32, 32, 32),
      .Background = Color.FromArgb(39, 39, 39),
      .Card = Color.FromArgb(45, 45, 45),
      .CardBorder = Color.FromArgb(61, 61, 61),
      .Text = Color.FromArgb(242, 242, 242),
      .TextSecondary = Color.FromArgb(166, 166, 166),
      .Accent = Color.FromArgb(76, 194, 255),
      .AccentText = Color.Black,
      .Hover = Color.FromArgb(45, 45, 45),
      .Selected = Color.FromArgb(53, 53, 53),
      .Track = Color.FromArgb(74, 74, 74)
   }

End Class

'--------------------------------------------------------------------------------------------------
' Colors for StatusStrip and ContextMenuStrip; read from the current theme on every paint
Public Class ThemedColorTable
   Inherits ProfessionalColorTable

   Private ReadOnly Property T As Theme
      Get
         Return CurrentTheme
      End Get
   End Property

   Public Overrides ReadOnly Property StatusStripGradientBegin As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property StatusStripGradientEnd As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property MenuBorder As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemBorder As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelected As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property SeparatorDark As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property SeparatorLight As Color
      Get
         Return T.Card
      End Get
   End Property

End Class

Public Class ThemedToolStripRenderer
   Inherits ToolStripProfessionalRenderer

   Public Sub New()
      MyBase.New(New ThemedColorTable())
      RoundedEdges = False
   End Sub

   Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
      e.TextColor = If(e.Item.Enabled, CurrentTheme.Text, CurrentTheme.TextSecondary)
      MyBase.OnRenderItemText(e)
   End Sub

   Protected Overrides Sub OnRenderToolStripBorder(e As ToolStripRenderEventArgs)
      If TypeOf e.ToolStrip Is ToolStripDropDown Then MyBase.OnRenderToolStripBorder(e) ' menus keep their border, the status bar does not
   End Sub

End Class
