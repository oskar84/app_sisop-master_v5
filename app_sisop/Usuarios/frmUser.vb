Imports Telerik.WinControls
Imports Telerik.WinControls.Enumerations
Imports Telerik.WinControls.UI

Public Class FrmUser
    Private _IDUser As Integer = 0
    Private _Nombre As String = String.Empty
    Private _user As String = String.Empty
    Private _Mail As String = String.Empty
    Private _Grupo As Integer = 0
    Private _Stat As Boolean = False
    Private _Bloq As Boolean = False

    Public Property userID As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _IDUser = value
        End Set
    End Property

    Public Property userNombre As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property userLogin As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _user = value
        End Set
    End Property

    Public Property userMail As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Mail = value
        End Set
    End Property

    Public Property userGroup As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _Grupo = value
        End Set
    End Property

    Public Property userStat As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _Stat = value
        End Set
    End Property

    Public Property userBloq As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _Bloq = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub execCargaWorkGroup()
        Try
            Dim _Datatable As New DataTable
            Dim varSQL As String = String.Empty

            varSQL &= " SELECT "
            varSQL &= " 		A.wgru_id, "
            varSQL &= " 		A.usu_id, "
            varSQL &= " 		A.wgr_id, "
            varSQL &= " 		B.wgr_name "
            varSQL &= " FROM "
            varSQL &= " 		workgroup_usuario A "
            varSQL &= " 	LEFT OUTER JOIN "
            varSQL &= " 		workgroup B "
            varSQL &= " 	ON "
            varSQL &= " 		A.wgr_id = B.wgr_id "
            varSQL &= String.Format(" WHERE usu_id = {0} ", _IDUser)

            _Datatable = dbSQL.fncSelect(varSQL)


            For Each _row As DataRow In _Datatable.Rows
                txtGrupo.Text &= _row("wgr_name") & ";"
            Next

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargaRoles()
        execCargaGrupos()
        If _IDUser > 0 Then
            txtMail.Text = _Mail
            txtNombre.Text = _Nombre
            txtUsuario.Text = _user
            cmbGrupo.SelectedValue = _Grupo

            If _Stat Then
                btnActivo.ToggleState = ToggleState.On
            Else
                btnActivo.ToggleState = ToggleState.Off
            End If
            If _Bloq Then
                btnBloqueado.ToggleState = ToggleState.On
            Else
                btnBloqueado.ToggleState = ToggleState.Off
            End If
            execCargaWorkGroup()
        End If
        txtUsuario.Focus()
    End Sub

    Private Sub CargaRoles()
        Try
            Dim _dataTable As New DataTable
            _dataTable = dbSQL.fncSelect("grup_id, grup_name", "grupo", String.Format("grup_stat = 1"))
            cmbGrupo.DataSource = _dataTable
            cmbGrupo.ValueMember = "grup_id"
            cmbGrupo.DisplayMember = "grup_name"
            cmbGrupo.SelectedIndex = -1

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If _IDUser > 0 Then
            execActualiza()
        Else
            execGraba()
        End If
    End Sub

    Private Sub execActualiza()
        Try
            If fncValidaControles() Then
                Dim varSQL As String = String.Empty
                varSQL = String.Format("usu_login = '{0}', ", txtUsuario.Text)
                varSQL &= String.Format("usu_name = '{0}', ", txtNombre.Text)
                varSQL &= String.Format("usu_mail = '{0}', ", txtMail.Text)
                varSQL &= String.Format("grup_id = '{0}', ", cmbGrupo.SelectedValue)

                'Si el password contiene un dato lo actualizamos
                If txtPassword.Text.Length > 0 Then
                    varSQL &= String.Format("usu_pass = '{0}', ", dbEncrypt.Encrypt(txtPassword.Text))
                    varSQL &= String.Format("usu_flogin = 1 ,")
                End If

                If btnActivo.ToggleState = Enumerations.ToggleState.On Then
                    varSQL &= String.Format("usu_stat = 1, ")
                Else
                    varSQL &= String.Format("usu_stat = 0, ")
                End If

                If btnBloqueado.ToggleState = Enumerations.ToggleState.On Then
                    varSQL &= String.Format("usu_bloq = 1 ")
                Else
                    varSQL &= String.Format("usu_bloq = 0 ")
                End If

                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("usuario", varSQL, String.Format("usu_id = {0}", _IDUser), _IDUser, clSQL.opcion.no)

                'Elimina los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    dbSQL.fncDelete("workgroup_usuario", "usu_id = " & _IDUser, clSQL.opcion.no)
                End If

                'Graba los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    For Each value As RadTokenizedTextItem In txtGrupo.Items
                        dbSQL.fncSqlInsertDetalle("workgroup_usuario", "usu_id, wgr_id", _IDUser & ", " & value.Value)
                    Next
                End If

                dbSQL.fncInsertDetalle(clSQL.opcion.no)

                dbSQL.transaccionTermina()
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Sub execCargaGrupos()
        Try

            Dim varSQL As String = String.Empty
            Dim _DatatableGroup As New DataTable

            varSQL = "SELECT * FROM workgroup"

            _DatatableGroup = dbSQL.fncSelect(varSQL)

            txtGrupo.AutoCompleteDataSource = _DatatableGroup
            txtGrupo.AutoCompleteDisplayMember = "wgr_name"
            txtGrupo.AutoCompleteValueMember = "wgr_id"
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execGraba()
        Try
            If fncValidaControles() Then
                'Grabamos
                Dim varSQLCampos As String = String.Empty
                Dim varSQLValores As String = String.Empty
                Dim varIdentity As String = 0

                varSQLCampos = "usu_name, "
                varSQLCampos &= "usu_login, "
                varSQLCampos &= "usu_pass, "
                varSQLCampos &= "usu_mail, "
                varSQLCampos &= "usu_stat, "
                varSQLCampos &= "usu_bloq, "
                varSQLCampos &= "grup_id "

                varSQLValores = String.Format("'{0}', ", txtNombre.Text)
                varSQLValores &= String.Format("'{0}', ", txtUsuario.Text)
                varSQLValores &= String.Format("'{0}', ", dbEncrypt.Encrypt(txtPassword.Text))
                varSQLValores &= String.Format("'{0}', ", txtMail.Text)

                If btnActivo.ToggleState = Enumerations.ToggleState.On Then
                    varSQLValores &= String.Format("1, ")
                Else
                    varSQLValores &= String.Format("0, ")
                End If

                If btnBloqueado.ToggleState = Enumerations.ToggleState.On Then
                    varSQLValores &= String.Format("1, ")
                Else
                    varSQLValores &= String.Format("0, ")
                End If

                varSQLValores &= String.Format("{0} ", cmbGrupo.SelectedValue)

                dbSQL.transaccionInicia()
                dbSQL.fncInsert("usuario", varSQLCampos, varSQLValores, clSQL.opcion.no)
                varIdentity = dbSQL.fncRetornaScopIdentity

                'Graba los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    For Each value As RadTokenizedTextItem In txtGrupo.Items
                        dbSQL.fncSqlInsertDetalle("workgroup_usuario", "usu_id, wgr_id", varIdentity & ", " & value.Value)
                    Next
                End If
                dbSQL.fncInsertDetalle(clSQL.opcion.no)

                dbSQL.transaccionTermina()
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function fncValidaControles() As Boolean
        Try
            Dim _Flag As Boolean = True

            'Validamos el correo
            If txtMail.Text.Length > 0 Then
                ErrorPro.SetError(txtMail, "")
            Else
                ErrorPro.SetError(txtMail, "Favor de Colocar el correo")
                _Flag = False
            End If

            'Se valida el nombre del usuario
            If txtNombre.Text.Length > 0 Then
                ErrorPro.SetError(txtNombre, "")
            Else
                ErrorPro.SetError(txtNombre, "Favor de colocar el nombre de la persona")
                _Flag = False
            End If

            'Se valida el usuario
            If txtUsuario.Text.Length > 0 Then
                If _IDUser = 0 Then
                    If dbSQL.fncRegistroExiste("usu_login", "usuario", String.Format("usu_login = '{0}'", txtUsuario.Text)) Then
                        ErrorPro.SetError(txtUsuario, "Este usuario ya existe")
                        _Flag = False
                    Else
                        ErrorPro.SetError(txtUsuario, "")
                    End If
                Else
                    If dbSQL.fncRegistroExiste("usu_login", "usuario", String.Format("usu_login = '{0}' AND usu_id not in({1})", txtUsuario.Text, _IDUser)) Then
                        ErrorPro.SetError(txtUsuario, "Este usuario ya existe")
                        _Flag = False
                    Else
                        ErrorPro.SetError(txtUsuario, "")
                    End If
                End If
            Else
                ErrorPro.SetError(txtUsuario, "Favor de Especificar Usuario")
                _Flag = False
            End If

            'Valida el grupo al que pertenece
            If txtGrupo.Text.Length > 0 Then
                For Each value As RadTokenizedTextItem In txtGrupo.Items
                    If value.Value Is Nothing Then
                        ErrorPro.SetError(txtGrupo, "Debes de seleccionar un grupo valido")
                        _Flag = False
                    Else
                        ErrorPro.SetError(txtGrupo, "")
                    End If
                Next
            Else
                ErrorPro.SetError(txtGrupo, "Debes de seleccionar un grupo para este servidor")
                _Flag = False
            End If

            'Validamos el grupo o rol del usuario
            If cmbGrupo.SelectedIndex > -1 Then
                ErrorPro.SetError(cmbGrupo, "")
            Else
                ErrorPro.SetError(cmbGrupo, "Debe seleccionar un Grupo")
                _Flag = False
            End If

            'Se valida si es usuario nuevo o actilizacion
            If _IDUser = 0 Then
                If txtPassword.Text.Length > 6 Then
                    If Not txtPassword.Text = txtPassword2.Text Then
                        ErrorPro.SetError(txtPassword, "Las contraseñas no coinciden")
                        _Flag = False
                    End If
                Else
                    ErrorPro.SetError(txtPassword, "Favor colocar contraseña mayor a 6 Digitos")
                    _Flag = False
                End If
            End If
            Return _Flag
        Catch ex As Exception
            Return False
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Private Sub btnBloqueado_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles btnBloqueado.ToggleStateChanged
        If btnBloqueado.ToggleState = ToggleState.On Then
            btnBloqueado.Text = "Bloqueado"
            btnBloqueado.Image = My.Resources.employee_man_lock16x16
        Else
            btnBloqueado.Text = "Desbloqueado"
            btnBloqueado.Image = My.Resources.employee_man_unlock16x16
        End If
    End Sub

    Private Sub btnActivo_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles btnActivo.ToggleStateChanged
        If Not btnActivo.ToggleState = ToggleState.On Then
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
