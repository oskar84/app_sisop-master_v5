Imports Telerik.WinControls

Public Class FrmProxy
    Private _proxy As String = String.Empty
    Private _USer As String = String.Empty
    Private _Pass As String = String.Empty
    Private _Bool As Boolean = False


    Public Property Proxy As String
        Get
            Return _proxy
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property USer As String
        Get
            Return _USer
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property Pass As String
        Get
            Return _Pass
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property Cancel As Boolean
        Get
            Return _Bool
        End Get
        Set(value As Boolean)

        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub


    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        _proxy = String.Format("http://{0}:{1}", txtProxy.Text, txtPuerto.Text)
        _USer = txtUsuario.Text
        _Pass = txtPass.Text
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        _Bool = True
        Me.Close()
    End Sub

    Private Sub FrmProxy_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPass.KeyDown, txtProxy.KeyDown, txtPuerto.KeyDown, txtUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnOk_Click(sender, e)
        End If
    End Sub
End Class
