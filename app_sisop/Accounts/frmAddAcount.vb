Imports Telerik.WinControls
Imports Telerik.WinControls.Enumerations

Public Class FrmAddAcount

    Private _idServer As Integer
    Private _ID As Integer
    Private _Name As String
    Private _Domain As String
    Private _UserStat As Boolean = False
    Private _FlagCarga As Boolean = False

    Public Property idServer As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _idServer = value
        End Set
    End Property

    Public Property idUser As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property

    Public Property nameUser As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Name = value
        End Set
    End Property

    Public Property domainUser As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Domain = value
        End Set
    End Property

    Public Property userstat As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _UserStat = value
        End Set
    End Property

    Public Property flagCarga As Boolean
        Get
            Return _FlagCarga
        End Get
        Set(value As Boolean)

        End Set
    End Property

    Private Sub FrmAddAcount_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmAddAcount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _ID > 0 Then
            txtDominio.Text = _Domain
            txtUsuario.Text = _Name
            If _UserStat Then
                btnActivo.ToggleState = ToggleState.On
            Else
                btnActivo.ToggleState = ToggleState.Off
            End If
            Me.Text = "Editar Usuario"
        End If
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If _ID > 0 Then
            execActualiza()
        Else
            execGraba()
        End If

    End Sub

    Private Sub execActualiza()
        Try
            If fncValidaControles() Then
                Dim varSQL As String = String.Empty

                varSQL = String.Format("acc_name = '{0}', ", txtUsuario.Text)

                If txtPassword.Text.Length > 0 Then
                    varSQL &= String.Format("acc_pass = '{0}', ", dbEncrypt.Encrypt(txtPassword.Text))
                End If

                varSQL &= String.Format("acc_domain = '{0}', ", txtDominio.Text)

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQL &= String.Format("acc_stat = 1 ")
                Else
                    varSQL &= String.Format("acc_stat = 0 ")
                End If

                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("account", varSQL, String.Format("acc_id = {0}", _ID), _ID, clSQL.opcion.no)
                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execGraba()
        Try
            If fncValidaControles() Then
                Dim varSqlCampos As String = String.Empty
                Dim varSqlValores As String = String.Empty
                varSqlCampos = "acc_name, acc_pass, "
                varSqlValores = String.Format("'{0}', ", txtUsuario.Text)
                varSqlValores &= String.Format("'{0}', ", dbEncrypt.Encrypt(txtPassword.Text))

                If txtDominio.Text.Length > 0 Then
                    varSqlCampos &= "acc_domain, "
                    varSqlValores &= String.Format("'{0}', ", txtDominio.Text)
                End If

                varSqlCampos &= "acc_stat, srv_id"

                If btnActivo.ToggleState = ToggleState.On Then
                    varSqlValores &= String.Format("1, ")
                Else
                    varSqlValores &= String.Format("0, ")
                End If

                varSqlValores &= String.Format("{0} ", _idServer)

                dbSQL.transaccionInicia()
                dbSQL.fncInsert("account", varSqlCampos, varSqlValores, clSQL.opcion.no)
                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function fncValidaControles() As Boolean
        Try
            Dim Flag As Boolean = True

            If txtUsuario.Text.Length > 0 Then
                ErrorPro.SetError(txtUsuario, "")
            Else
                ErrorPro.SetError(txtUsuario, "Este campo es necesario")
                Flag = False
            End If

            If _ID = 0 Then
                If txtPassword.Text.Length > 0 Then
                    ErrorPro.SetError(txtPassword, "")
                Else
                    ErrorPro.SetError(txtPassword, "Este campo es necesario")
                    Flag = False
                End If
            End If

            Return Flag
        Catch ex As Exception
            Return False
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Private Sub btnActivo_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles btnActivo.ToggleStateChanged
        If Not (btnActivo.ToggleState = ToggleState.On) Then
            btnActivo.Image = My.Resources.employee_man_disable16x16
            btnActivo.Text = "Inactivo"
        Else
            btnActivo.Image = My.Resources.employee_man16x16
            btnActivo.Text = "Activo"
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
