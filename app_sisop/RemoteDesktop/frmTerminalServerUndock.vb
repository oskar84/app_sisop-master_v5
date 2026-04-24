Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls

Public Class FrmTerminalServerUndock
    Private _rdp As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting

    Public Property execUndok As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting
        Get
            Return _rdp
        End Get
        Set(value As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
            _rdp = value
        End Set
    End Property

    Private Sub FrmTerminalServerUndock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        SplitPanel1.Controls.Add(_rdp)
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub
End Class
