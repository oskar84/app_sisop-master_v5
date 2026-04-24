Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls

Public Class frmchangepass

    Private _IDUser As Integer = 0
    Private _FlagResetPassword As Boolean = False

    Public Property userID As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _IDUser = value
        End Set
    End Property

    Public Property _ResetPassword As Boolean
        Get
            Return False
        End Get
        Set(value As Boolean)
            _FlagResetPassword = value
        End Set
    End Property

    Private Sub txtUser_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUser.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnOk_Click(sender, e)
        End If
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If txtPassword.Text.Length > 0 And txtUser.Text.Length > 0 Then
            If txtPassword.Text = txtUser.Text Then
                If _FlagResetPassword Then
                    actualizaPassword()
                Else
                    If ValidatePassword(txtPassword.Text) Then
                        actualizaPassword()
                    Else
                        lblMessage.Visible = True
                        lblMessage.Text = "La contraseña no cumple los requisitos"
                    End If
                End If
            Else
                lblMessage.Visible = True
                lblMessage.Text = "Las contraseñas no coinciden"
            End If
        Else
            ErrorPro.SetError(txtPassword, "Campo obligatorio")
            ErrorPro.SetError(txtUser, "Campo obligatorio")
        End If
    End Sub

    Private Sub actualizaPassword(Optional _Password As String = "")
        Try
            Dim varQuery As String = String.Empty
            dbSQL.transaccionInicia()
            If _IDUser > 0 Then
                dbSQL.fncUpdate("usuario", String.Format("usu_pass = '{0}', usu_flogin = 1", dbEncrypt.Encrypt(txtPassword.Text)), _
                            String.Format("usu_id = {0}", _IDUser), _IDUser, clSQL.opcion.no)
            Else
                dbSQL.fncUpdate("usuario", String.Format("usu_pass = '{0}', usu_flogin = 0", dbEncrypt.Encrypt(txtPassword.Text)), _
                            String.Format("usu_id = {0}", G_USER_ID), G_USER_ID, clSQL.opcion.no)
            End If
            dbSQL.transaccionTermina()

            If G_USER_GROUP = enumGruposUser.proveedor Then
                FrmTerminalServer.Show()
            Else
                MDI.Show()
            End If
            Me.Close()
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje("Hubo un inconveniente, intente de nuevo", clSQL.opcion.si)
            Frmlogin.Show()
        End Try
    End Sub

    Private Sub frmchangepass_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Frmlogin.Show()
            Me.Close()
        End If
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub frmchangepass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
    End Sub
End Class
