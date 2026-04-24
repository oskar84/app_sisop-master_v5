Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.Enumerations
Imports System.Configuration

Public Class frmProvAccessAddAlter
    Private _DataTableUser As New DataTable
    Private _DataTableServer As New DataTable

    Private _DataTableUsuariosdb As New DataTable
    Private _DataTableServerdb As New DataTable
    Private _DataTableAccountdb As New DataTable
    Private _DataTableNetworkdb As New DataTable


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub FrmProvAccess_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub GeneraDataTable()
        Try
            'Servidor
            _DataTableServer.Columns.Add("srv_id", Type.GetType("System.Int64"))
            _DataTableServer.Columns.Add("srv_name", Type.GetType("System.String"))
            _DataTableServer.Columns.Add("srv_hostname", Type.GetType("System.String"))
            _DataTableServer.Columns.Add("srv_desc", Type.GetType("System.String"))
            'Credenciales
            _DataTableServer.Columns.Add("acc_id", Type.GetType("System.Int64"))
            _DataTableServer.Columns.Add("acc_name", Type.GetType("System.String"))
            _DataTableServer.Columns.Add("acc_domain", Type.GetType("System.String"))
            'Enlaces
            _DataTableServer.Columns.Add("net_id", Type.GetType("System.Int64"))
            _DataTableServer.Columns.Add("net_ip", Type.GetType("System.String"))
            _DataTableServer.Columns.Add("net_nat", Type.GetType("System.String"))
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmProvAccess_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CommandBarStripElement2.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
            CommandBarStripElement3.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed

            dtgAccount.EnableAlternatingRowColor = True
            dtgNetwork.EnableAlternatingRowColor = True
            dtgServer.EnableAlternatingRowColor = True
            dtgServerAcc.EnableAlternatingRowColor = True
            dtgUsers.EnableAlternatingRowColor = True
            dtgUsersAcc.EnableAlternatingRowColor = True


            GeneraDataTable()
            DocumentTabStrip1.TabStripVisible = False
            DocumentTabStrip2.TabStripVisible = False
            DocumentTabStrip3.TabStripVisible = False
            DocumentTabStrip4.TabStripVisible = False
            DocumentTabStrip5.TabStripVisible = False
            DocumentTabStrip8.TabStripVisible = False
            dtpEnd.Value = Date.Now.AddHours(2)
            dtpStart.Value = Date.Now

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    ''' <summary>
    ''' Metodo para cargar los Servidores de la base de datos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaServidor(ByVal _Name As String)
        Try
            If _Name.Length > 0 Then

                Dim varSQL As String = String.Empty
                varSQL = String.Format("SELECT srv_id, srv_name, srv_hostname, srv_desc FROM server WHERE srv_name LIKE '%{0}%' OR srv_hostname LIKE '%{0}%' AND srv_stat = 1", _Name)
                _DataTableServerdb = dbSQL.fncSelect(varSQL)
                dtgServer.DataSource = _DataTableServerdb
                'dtgServer.Focus()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar los Accounts de la base de datos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaAccounts(ByVal _IDServer As Integer)
        Try
            If _IDServer > 0 Then

                Dim varSQL As String = String.Empty
                varSQL = String.Format("SELECT acc_id, acc_name, acc_domain, srv_id FROM account WHERE srv_id = {0} AND acc_stat = 1", _IDServer)
                _DataTableAccountdb = dbSQL.fncSelect(varSQL)
                dtgAccount.DataSource = _DataTableAccountdb
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar las direcciones IP de la base de datos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaNetworks(ByVal _IDServer As Integer)
        Try
            If _IDServer > 0 Then

                Dim varSQl As String = String.Empty
                varSQl = String.Format("SELECT net_id, net_ip, net_nat, srv_id FROM network WHERE srv_id ={0} AND net_stat = 1", _IDServer)
                _DataTableNetworkdb = dbSQL.fncSelect(varSQl)
                dtgNetwork.DataSource = _DataTableNetworkdb
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar los usuario de la base e datos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaUsuarios(ByVal _Cadena As String)
        Try
            If _Cadena.Length > 0 Then

                Dim varSQl As String = String.Empty
                varSQl = String.Format("SELECT usu_id, usu_name, usu_login FROM usuario WHERE usu_login LIKE '%{0}%' OR usu_name LIKE '%{0}%' AND usu_stat = 1 AND grup_id = {1}", _Cadena, CInt(enumGruposUser.proveedor))
                _DataTableUsuariosdb = dbSQL.fncSelect(varSQl)
                dtgUsers.DataSource = _DataTableUsuariosdb
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Clic en la columna agregar del dtgUsers
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dtgUsers_CommandCellClick(sender As Object, e As EventArgs) Handles dtgUsers.CommandCellClick
        If dtgUsers.CurrentColumn.Name = "AddUser" Then
            execAddUser(dtgUsers.CurrentRow.Cells("usu_id").Value, _
                        dtgUsers.CurrentRow.Cells("usu_name").Value, _
                        dtgUsers.CurrentRow.Cells("usu_login").Value)
        End If
    End Sub

    ''' <summary>
    ''' Clic en la columna agregar del dtgServer
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dtgServer_CommandCellClick(sender As Object, e As EventArgs) Handles dtgServer.CommandCellClick
        If dtgServer.CurrentColumn.Name = "addServer" Then

            Dim _ServerID As Integer = 0
            Dim _ServerName As String = String.Empty
            Dim _ServerHostname As String = String.Empty
            Dim _ServerDesc As String = String.Empty
            Dim _AccountID As Integer = 0
            Dim _AccountName As String = String.Empty
            Dim _AccountDomain As String = String.Empty
            Dim _NetworkID As Integer = 0
            Dim _NetworkIP As String = String.Empty
            Dim _NetworkNat As String = String.Empty

            If dtgServer.Rows.Count > 0 Then
                _ServerID = dtgServer.CurrentRow.Cells("srv_id").Value
                _ServerName = dtgServer.CurrentRow.Cells("srv_name").Value
                _ServerHostname = dtgServer.CurrentRow.Cells("srv_hostname").Value
                _ServerDesc = dtgServer.CurrentRow.Cells("srv_desc").Value
            End If

            If dtgAccount.Rows.Count > 0 Then
                _AccountID = dtgAccount.CurrentRow.Cells("acc_id").Value
                _AccountName = dtgAccount.CurrentRow.Cells("acc_name").Value


                If IsDBNull(dtgAccount.CurrentRow.Cells("acc_domain").Value) Then
                    _AccountDomain = ""
                Else
                    _AccountDomain = dtgAccount.CurrentRow.Cells("acc_domain").Value
                End If
            End If

            If dtgNetwork.Rows.Count > 0 Then
                _NetworkID = dtgNetwork.CurrentRow.Cells("net_id").Value
                _NetworkIP = dtgNetwork.CurrentRow.Cells("net_ip").Value


                If IsDBNull(dtgNetwork.CurrentRow.Cells("net_nat").Value) Then
                    _NetworkNat = ""
                Else
                    _NetworkNat = dtgNetwork.CurrentRow.Cells("net_nat").Value
                End If
            End If

            If _AccountName.Length > 0 Then
                execAddServer(_ServerID, _
                              _ServerName, _
                              _ServerHostname, _
                              _ServerDesc, _
                              _AccountID, _
                              _AccountName, _
                              _AccountDomain, _
                              _NetworkID, _
                              _NetworkIP, _
                              _NetworkNat)
            End If

        End If
    End Sub

    Private Sub dtgServer_CurrentRowChanged(sender As Object, e As CurrentRowChangedEventArgs) Handles dtgServer.CurrentRowChanged
        Try
            If dtgServer.CurrentRow.Index >= 0 Then
                CargaNetworks(dtgServer.CurrentRow.Cells("srv_id").Value)
                CargaAccounts(dtgServer.CurrentRow.Cells("srv_id").Value)
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Accion para buscar un usuario
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub txtBuscaUsuario_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscaUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            CargaUsuarios(txtBuscaUsuario.Text)
        End If
    End Sub

    ''' <summary>
    ''' Accion para buscar un servidor
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub txtBuscaServidor_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscaServidor.KeyDown
        If e.KeyCode = Keys.Enter Then
            CargaServidor(txtBuscaServidor.Text)
        End If
    End Sub

    ''' <summary>
    ''' Metodo para agregar un servidor
    ''' </summary>
    ''' <param name="_IDserver">ID Servidor</param>
    ''' <param name="_NameServer">Nombre del servidor</param>
    ''' <param name="_Hostaname">Hostname</param>
    ''' <param name="_Desc">Descripcion</param>
    ''' <remarks></remarks>
    Private Sub execAddServer(ByVal _IDserver As Integer, ByVal _NameServer As String, _
                              ByVal _Hostaname As String, ByVal _Desc As String, _
                              ByVal _IDAccount As Integer, ByVal _NameUser As String, ByVal _DomainUser As String, _
                              ByVal _IdNetworl As Integer, ByVal _IP As String, ByVal _Nat As String)
        Try
            Dim _FlagExiste As Boolean = False

            'Revisamos que no exista
            For Each _row As DataRow In _DataTableServer.Rows
                If _row("srv_id") = _IDserver Then
                    _FlagExiste = True
                    Exit For
                End If
            Next

            'Si no existe lo agregamos
            If Not _FlagExiste Then
                _DataTableServer.Rows.Add(_IDserver, _NameServer, _Hostaname, _Desc, _
                                          _IDAccount, _NameUser, _DomainUser, _
                                          _IdNetworl, _IP, _Nat)
            End If

            'Mostramos el contenido del datatable en el datagridview
            dtgServerAcc.DataSource = _DataTableServer
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para agregar un usuario al acceso
    ''' </summary>
    ''' <param name="_ID">ID del usuario</param>
    ''' <param name="_login">Usuario del sistema</param>
    ''' <param name="_name">Nombre del usaurio</param>
    ''' <remarks></remarks>
    Private Sub execAddUser(ByVal _ID As Integer, ByVal _login As String, ByVal _name As String)
        Try
            Dim _FlagExiste As Boolean = False
            'Copiamos la estructura del datatable
            If _DataTableUser.Columns.Count = 0 Then
                _DataTableUser = _DataTableUsuariosdb.Clone
            End If

            'Revisamos que no exista
            For Each _row As DataRow In _DataTableUser.Rows
                If _row("usu_id") = _ID Then
                    _FlagExiste = True
                    Exit For
                End If
            Next

            'Si no existe lo agregamos
            If Not _FlagExiste Then
                _DataTableUser.Rows.Add(_ID, _login, _name)
            End If

            'Mostramos el contenido del datatable en el datagridview
            dtgUsersAcc.DataSource = _DataTableUser

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para eliminar un usuario agregado al acceso
    ''' </summary>
    ''' <param name="_ID">ID del usuario</param>
    ''' <remarks></remarks>
    Private Sub execDelUser(ByVal _ID As Integer)
        Try
            For Each _row As DataRow In _DataTableUser.Rows
                If _row("usu_id") = _ID Then
                    _row.Delete()
                    Exit For
                End If
            Next

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para eliminar un Servidor agregado al acceso
    ''' </summary>
    ''' <param name="_ID">ID del Servidor</param>
    ''' <remarks></remarks>
    Private Sub execDelServer(ByVal _ID As Integer)
        Try
            'Borramos el server
            For Each _row As DataRow In _DataTableServer.Rows
                If _row("srv_id") = _ID Then
                    _row.Delete()
                    Exit For
                End If
            Next

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgUsersAcc_CommandCellClick(sender As Object, e As System.EventArgs) Handles dtgUsersAcc.CommandCellClick
        If dtgUsersAcc.CurrentColumn.Name = "DelUser" Then
            execDelUser(dtgUsersAcc.CurrentRow.Cells("usu_id").Value)
        End If
    End Sub

    Private Sub dtgServerAcc_CommandCellClick(sender As Object, e As EventArgs) Handles dtgServerAcc.CommandCellClick
        If dtgServerAcc.CurrentColumn.Name = "DelServer" Then
            execDelServer(dtgServerAcc.CurrentRow.Cells("srv_id").Value)
        End If
    End Sub

    Private Sub btnActivo_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles btnActivo.ToggleStateChanged
        If Not (btnActivo.ToggleState = ToggleState.On) Then
            btnActivo.Image = My.Resources.employee_man_disable16x16
            btnActivo.Text = "Inactivo"
        Else
            btnActivo.Image = My.Resources.employee_man16x16
            btnActivo.Text = "Activo"
        End If
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        GrabaAcceso()
    End Sub

    ''' <summary>
    ''' Metodo para grabar los accesos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GrabaAcceso()
        Try
            If ValidaControles() Then
                'Iniciamos grabacion de permisos en base de datos
                dbSQL.transaccionInicia()
                'Grabamos encabezado
                For Each _RowUser As DataRow In _DataTableUser.Rows
                    Dim varSQLCampos As String = String.Empty
                    Dim varSQLValores As String = String.Empty
                    Dim varIdentity As Integer = 0

                    varSQLCampos = "pacc_date, "
                    varSQLCampos &= "pacc_ambiente, "
                    varSQLCampos &= "pacc_reason, "
                    varSQLCampos &= "usu_id, "
                    varSQLCampos &= "pacc_stat, "
                    varSQLCampos &= "usu_id_asig, "
                    varSQLCampos &= "pacc_date_start, "
                    varSQLCampos &= "pacc_date_end "

                    varSQLValores = String.Format("GETDATE(), ")

                    If txtAmbiente.Visible Then
                        varSQLValores &= String.Format("'{0}', ", txtAmbiente.Text)
                    Else
                        varSQLValores &= String.Format("'{0}', ", "")
                    End If

                    varSQLValores &= String.Format("'{0}', ", txtMotivo.Text)
                    varSQLValores &= String.Format("'{0}', ", _RowUser("usu_id"))

                    If btnActivo.ToggleState = ToggleState.On Then
                        varSQLValores &= String.Format("1, ")
                    Else
                        varSQLValores &= String.Format("0, ")
                    End If

                    varSQLValores &= String.Format("'{0}', ", G_USER_ID)
                    varSQLValores &= String.Format("'{0}', ", dtpStart.Value.ToString("yyyy-MM-dd HH:mm:ss"))
                    varSQLValores &= String.Format("'{0}' ", dtpEnd.Value.ToString("yyyy-MM-dd HH:mm:ss"))

                    dbSQL.fncInsert("provider_access", varSQLCampos, varSQLValores, clSQL.opcion.no)
                    varIdentity = dbSQL.fncRetornaScopIdentity

                    'Grabamos el primer detalle
                    For Each _RowDet As DataRow In _DataTableServer.Rows
                        varSQLCampos = String.Empty
                        varSQLValores = String.Empty

                        varSQLCampos &= "paccd_stat, "
                        varSQLCampos &= "paccd_date, "
                        varSQLCampos &= "srv_id, "
                        varSQLCampos &= "acc_id, "
                        varSQLCampos &= "net_id, "
                        varSQLCampos &= "pacc_id "

                        If btnActivo.ToggleState = ToggleState.On Then
                            varSQLValores &= String.Format("1, ")
                        Else
                            varSQLValores &= String.Format("0, ")
                        End If

                        varSQLValores &= String.Format("GETDATE(), ")
                        varSQLValores &= String.Format("'{0}', ", _RowDet("srv_id"))
                        varSQLValores &= String.Format("'{0}', ", _RowDet("acc_id"))
                        varSQLValores &= String.Format("'{0}', ", _RowDet("net_id"))
                        varSQLValores &= String.Format("'{0}' ", varIdentity)
                        'Concatenamos el detalle
                        dbSQL.fncSqlInsertDetalle("provider_access_det", varSQLCampos, varSQLValores)
                    Next
                    'Enviamos el detalle
                    dbSQL.fncInsertDetalle(clSQL.opcion.no)
                    dbSQL.fncExecuteSql("exec sp_access_notify " & varIdentity)
                Next
                dbSQL.transaccionTermina()
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para valida que los controles estan llenos correctamente
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ValidaControles() As Boolean
        Try
            Dim _flag As Boolean = True

            If txtAmbiente.Visible Then
                If txtAmbiente.Text.Length > 0 Then
                    ErrorPro.SetError(txtAmbiente, "")
                Else
                    ErrorPro.SetError(txtAmbiente, "Este campo es necesario")
                End If
            End If

            If txtMotivo.Text.Length > 0 Then
                ErrorPro.SetError(txtMotivo, "")
            Else
                ErrorPro.SetError(txtMotivo, "Este campo es necesario")
                _flag = False
            End If

            If _DataTableServer.Rows.Count = 0 Then
                dtgServerAcc.TableElement.TextAlignment = ContentAlignment.MiddleCenter
                dtgServerAcc.TableElement.Text = "No tiene ningun Servidor"
                _flag = False
            End If

            If _DataTableUser.Rows.Count = 0 Then
                dtgUsersAcc.TableElement.TextAlignment = ContentAlignment.MiddleCenter
                dtgUsersAcc.TableElement.Text = "No tiene ningun Usuario"
                _flag = False
            End If

            'Validamos que no exista un registro activo para este usuario
            For Each _Row As GridViewRowInfo In dtgUsersAcc.Rows
                Dim varWhere As String = String.Empty
                varWhere &= String.Format(" ('{0}' between pacc_date_start and pacc_date_end ", dtpStart.Value.ToString("yyyy-MM-dd HH:mm:ss"))
                varWhere &= String.Format(" OR '{0}' between pacc_date_start and pacc_date_end) ", dtpEnd.Value.ToString("yyyy-MM-dd HH:mm:ss"))
                varWhere &= String.Format(" AND usu_id  = {0} ", _Row.Cells("usu_id").Value)
                varWhere &= String.Format(" AND pacc_stat = 1 ")

                If dbSQL.fncRegistroExiste("pacc_id", "provider_access", varWhere) Then
                    'ErrorPro.SetError(dtgServerAcc, String.Format("los usuarios en rojo, tiene un acceso vigente", _Row.Cells(1)))
                    dbSQL.Mensaje("los usuarios en rojo, tiene un acceso vigente")

                    _Row.Cells("usu_login").Style.CustomizeFill = True
                    _Row.Cells("usu_login").Style.DrawFill = True
                    _Row.Cells("usu_login").Style.BackColor = Color.Red

                    _Row.Cells("usu_name").Style.CustomizeFill = True
                    _Row.Cells("usu_name").Style.DrawFill = True
                    _Row.Cells("usu_name").Style.BackColor = Color.Red

                    _flag = False
                Else
                    dtgUsersAcc.Rows(_Row.Index).Cells("usu_name").Style.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local)
                    dtgUsersAcc.Rows(_Row.Index).Cells("usu_name").Style.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local)
                    dtgUsersAcc.Rows(_Row.Index).Cells("usu_name").Style.ResetValue(LightVisualElement.TextAlignmentProperty, ValueResetFlags.Local)
                    dtgUsersAcc.Rows(_Row.Index).Cells("usu_name").Style.ResetValue(LightVisualElement.GradientStyleProperty, ValueResetFlags.Local)
                    ErrorPro.SetError(dtgServerAcc, "")
                End If
            Next

            Return _flag
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return False
        End Try
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
