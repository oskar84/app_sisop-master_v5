Imports Telerik.WinControls.UI.Localization
Imports System.Net.Sockets


Public Class Frmlogin

    Private _Telnet As Boolean = False

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If txtPassword.Text.Length > 0 And txtUser.Text.Length > 0 Then
            If Not _Telnet Then
                '_Conexion = _ConexionLocal 'String.Format("SERVER={0},{1};DATABASE={2};UID={3};PASSWORD={4};Connection Timeout=5", "Localhost", _Puerto, _DataBase, _Usuario, dbEncrypt.Decrypt(_Pass))
                G_THEME_NAME = "TelerikMetro"
                'Instalaciamos la Clase para podernos a la base de datos
                dbSQL = New clSQL(_ConexionLocal, G_THEME_NAME)
                G_LOCALDB = True
            End If

            validaUsuario()
        Else
            ErrorPro.SetError(txtPassword, "Campo Obligatorio")
            ErrorPro.SetError(txtUser, "Campo Obligatorio")
            txtUser.Focus()
        End If

    End Sub

    Private Function Validaservicio() As Boolean
        Try
            Dim _Valida As Boolean = True

            'Validamos Ping


        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function




    Private Sub RevisaAplicacionAbierta()
        Try
            'For Each _Process In Process.GetProcesses
            '    If _Process.ProcessName = "app_sisop" Then
            '        Application.Exit()
            '        Exit For
            '    End If
            'Next
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub Frmlogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RevisaAplicacionAbierta()
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        If G_FLAG_RESTART Then
            Me.WindowState = FormWindowState.Minimized
            G_FLAG_RESTART = 0
        End If
        txtUser.Focus()
        lblVersion.Text = "<html><b>Version:</b> " & Version_Aplicacion() & "</html>"
        lblMessage.Text = ""
        If _Reiniciar Then
            txtUser.Text = G_USER_LOGIN
            txtUser.Enabled = False
        End If
        Timer2.Enabled = True
        'fncValidaServer()
    End Sub

    ''' <summary>
    ''' Validamos los datos del usario para poder tener acceso
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub validaUsuario()
        Try
            Dim varQuery As String = String.Empty
            Dim varAccion As Integer = 0
            Dim _DataTable As New DataTable
            'Construimos la cadena de consulta para MSSQL
            varQuery = String.Format("EXEC sp_login '{0}', '{1}'", txtUser.Text.Replace("'", ""), dbEncrypt.Encrypt(txtPassword.Text.Replace("'", "")))
            'Obtenemos los datos de la base de datos
            _DataTable = dbSQL.fncSelect(varQuery)
            varAccion = _DataTable.Rows(0).Item("usu_stat")
            G_USER_ID = _DataTable.Rows(0).Item("usu_id")
            G_USER_LOGIN = _DataTable.Rows(0).Item("usu_login")
            G_USER_NAME = _DataTable.Rows(0).Item("usu_name")
            G_USER_GROUP = _DataTable.Rows(0).Item("grup_id")
            'Validamos segun la accion
            Select Case varAccion
                Case enumloginUser.incorrecto
                    lblMessage.Text = "<html>Usuario o Clave Invalidos</html>"
                    txtUser.Focus()
                Case enumloginUser.inactivo
                    lblMessage.Text = "<html>Este usuario no esta activo</html>"
                    txtUser.Focus()
                Case enumloginUser.bloqueado
                    lblMessage.Text = "<html>El usuario esta bloqueado</html>"
                    txtUser.Focus()
                Case enumloginUser.primerlogin
                    dbSQL.setIdUsuario = G_USER_ID
                    frmchangepass.Show()
                    execCargaWorkGroup()
                    Me.Close()
                Case enumloginUser.acceso
                    If G_USER_GROUP = enumGruposUser.proveedor Then
                        dbSQL.setIdUsuario = G_USER_ID
                        'frmkeylogger.Show()
                        'frmkeylogger.Hide()

                        FrmTerminalServer.Show()

                        'keylogger.Show()
                    Else
                        dbSQL.setIdUsuario = G_USER_ID
                        If G_FORM_START = "MDI" Then
                            MDI.Show()
                            execCargaWorkGroup()
                        Else
                            frmRPDAdm.Show()
                        End If

                    End If
                    Me.Close()
            End Select
        Catch ex As Exception
            dbSQL.Mensaje(String.Format("No se encuentra el servidor de Base de datos {0} Puede que no tenga acceso.{0}{0}{1}", vbCrLf, ex.Message), clSQL.opcion.si)
        End Try
    End Sub

    Private Sub execCargaWorkGroup()
        Try
            Dim varSQL As String = String.Empty
            varSQL &= "SELECT ISNULL(( "
            varSQL &= "		   SELECT "
            varSQL &= "           		B.wgr_name + ';' "
            varSQL &= "           FROM "
            varSQL &= "           		workgroup_usuario A "
            varSQL &= "           	LEFT OUTER JOIN "
            varSQL &= "           		workgroup B "
            varSQL &= "           	ON "
            varSQL &= "           		A.wgr_id = B.wgr_id "
            varSQL &= "           	WHERE usu_id = " & G_USER_ID
            varSQL &= "For XML PATH ('')), '') as encontrado "
            G_USER_WORKGROUP = dbSQL.fncRetornaValor(varSQL)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub txtUser_GotFocus(sender As Object, e As EventArgs) Handles txtUser.GotFocus
        txtUser.SelectAll()
    End Sub

    Private Sub txtUser_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUser.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtPassword_GotFocus(sender As Object, e As EventArgs) Handles txtPassword.GotFocus
        txtPassword.SelectAll()
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnOk_Click(sender, e)
        End If
    End Sub

    Private Sub Frmlogin_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If _Reiniciar Then
            txtPassword.Focus()
        Else
            txtUser.Focus()
        End If
        Timer1.Enabled = False
    End Sub

    Private Sub btnResetPass_Click(sender As Object, e As EventArgs) Handles btnResetPass.Click
        Try
            If txtUser.Text.Length > 0 Then
                Dim varResult As Boolean = False
                Dim _Password As String = CadenaAleatoria(8)
                varResult = dbSQL.fncRetornaValor(String.Format("EXEC sp_userResetPassword '{0}', '{1}', '{2}'", txtUser.Text, _Password, dbEncrypt.Encrypt(_Password)))
                If Not varResult Then
                    lblMessage.Text = "Este usuario no existe"
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    Private Sub fncValidaServer()
        Try
            Timer2.Enabled = False

            Dim client As New TcpClient(_Servidor, _Puerto)

            imgCheckServer.Image = My.Resources.ok_button16x16
            'Timer2.Enabled = True
            _Telnet = True
            G_THEME_NAME = "TelerikMetroBlue"
            sbtnSettings.Visible = True
            txtPassword.Enabled = True
            txtUser.Enabled = True
            btnOk.Enabled = True
            txtUser.Focus()
        Catch ex As Exception
            _Telnet = False
            imgCheckServer.Image = My.Resources.delete_button_error16x16
            'Timer2.Enabled = True
            txtPassword.Enabled = True
            txtUser.Enabled = True
            btnOk.Enabled = True
            txtUser.Focus()
        End Try
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        fncValidaServer()
    End Sub
End Class
