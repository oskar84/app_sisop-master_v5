Imports Telerik.WinControls
Imports Telerik.WinControls.Enumerations
Imports Telerik.WinControls.UI
Imports System.Collections.Specialized
Imports System.Windows

Public Class FrmAddServer
    Private _IDCompany As Integer
    Private _Company As String = String.Empty
    Private _ID As Integer
    Private _Name As String = String.Empty
    Private _Descripction As String = String.Empty
    Private _Stat As Boolean = False
    Private _flagCarga As Boolean = False
    Private _Hostname As String = String.Empty
    Private _FlagfrmCarga As Boolean = False
    Private _SystemOs As String = String.Empty
    Private _FlagVirtual As Boolean = False

    'Variables para el inventario
    Private _USerID As Integer
    Private _USer As String
    Private _Secure As Boolean
    Private _Warranty As DateTime
    Private _Maintenance As Boolean
    Private _Provider As String
    Private _valueq As Decimal
    Private _valueusd As Decimal
    Private _Responsable As String



    Public Property serverID As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property

    Public Property ServerVirtual As Boolean
        Get
            Return False
        End Get
        Set(value As Boolean)
            _FlagVirtual = value
        End Set
    End Property

    Public Property serverOS As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _SystemOs = value
        End Set
    End Property

    Public Property serverName As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Name = value
        End Set
    End Property

    Public Property serverDesc As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Descripction = value
        End Set
    End Property

    Public Property serverStat As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _Stat = value
        End Set
    End Property

    Public Property flagCarga As Boolean
        Get
            Return _flagCarga
        End Get
        Set(value As Boolean)

        End Set
    End Property

    Public Property serverCompany As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _IDCompany = value
        End Set
    End Property

    Public Property serverCompanyName As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Company = value
        End Set
    End Property

    Public Property serverHostname As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Hostname = value
        End Set
    End Property

    'Propiedades para El inventario de equipo
    Public Property IDUSuario As Integer
        Get
            Return _USerID
        End Get
        Set(value As Integer)
            _USerID = value
        End Set
    End Property

    Public Property Usuario As String
        Get
            Return _USer
        End Get
        Set(value As String)
            _USer = value
        End Set
    End Property

    Public Property Secure As Boolean
        Get
            Return _Secure
        End Get
        Set(value As Boolean)
            _Secure = value
        End Set
    End Property

    Public Property Maintenance As Boolean
        Get
            Return _Maintenance
        End Get
        Set(value As Boolean)
            _Maintenance = value
        End Set
    End Property

    Public Property Warranty As DateTime
        Get
            Return _Warranty
        End Get
        Set(value As DateTime)
            _Warranty = value
        End Set
    End Property

    Public Property Provider As String
        Get
            Return _Provider
        End Get
        Set(value As String)
            _Provider = value
        End Set
    End Property

    Public Property Valueq As Decimal
        Get
            Return _valueq
        End Get
        Set(value As Decimal)
            _valueq = value
        End Set
    End Property

    Public Property valueusd As Decimal
        Get
            Return _valueusd
        End Get
        Set(value As Decimal)
            _valueusd = value
        End Set
    End Property

    Public Property responsable As String
        Get
            Return _Responsable
        End Get
        Set(value As String)
            _Responsable = value
        End Set
    End Property
    'Fin de propiedades para el inventario de equipo



#Region "Company"
    Private _CompanyMeny As RadContextMenu
    Private _IDparent As Integer = 0
    Dim _DataTableCompany As New DataTable

    Private Sub CargaCompanias()
        Try
            Dim varSQl As String = String.Empty
            varSQl = String.Format("SELECT * FROM company")
            _DataTableCompany = dbSQL.fncSelect(varSQl)

            tvCompany.DisplayMember = "comp_name"
            tvCompany.ValueMember = "comp_id"
            tvCompany.ParentMember = "comp_id_parent"
            tvCompany.ChildMember = "comp_id"

            tvCompany.DataSource = _DataTableCompany
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub GeneraMeny(Optional ByVal _Delete As Boolean = False)
        Try
            _CompanyMeny = New RadContextMenu
            If _Delete = False Then
                Dim _menuNuevo As New RadMenuItem("Nuevo")
                AddHandler _menuNuevo.Click, AddressOf menuAgrega
                _menuNuevo.Image = My.Resources.company_add16x16
                _CompanyMeny.Items.Add(_menuNuevo)

                If Not tvCompany.SelectedNode.Parent Is Nothing Then
                    Dim _menuEditar As New RadMenuItem("Editar")
                    AddHandler _menuEditar.Click, AddressOf menuEdita
                    _menuEditar.Image = My.Resources.company_edit16x16
                    _CompanyMeny.Items.Add(_menuEditar)

                    Dim _menuElimina As New RadMenuItem("Eliminar")
                    AddHandler _menuElimina.Click, AddressOf menuElimina
                    _menuElimina.Image = My.Resources.company_delete216x16
                    _CompanyMeny.Items.Add(_menuElimina)
                End If
            Else
                Dim _menuElimina As New RadMenuItem("Eliminar")
                AddHandler _menuElimina.Click, AddressOf menuElimina
                _menuElimina.Image = My.Resources.company_delete216x16
                _CompanyMeny.Items.Add(_menuElimina)
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub menuAgrega()
        Try
            Dim _Node As New RadTreeNode
            tvCompany.AllowEdit = True

            _Node = tvCompany.SelectedNode.Nodes.Add("Nuevo")
            _Node.BeginEdit()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub menuElimina()
        Try
            If IsDBNull(tvCompany.SelectedNode.Value) Then
                tvCompany.SelectedNode.Remove()
            Else
                'Validamos que el nodo no contenga Servidores (Continuar)
                'RadMessageBox.SetThemeName(G_THEME_NAME)
                'Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar esta division?", "Elimar Division", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                'If ds = Windows.Forms.DialogResult.Yes Then
                '    Dim varFlag As Boolean = True
                '    varFlag = dbSQL.fncRegistroExiste("srv_id", "server", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value))
                '    If varFlag Then
                '        dbSQL.Mensaje("No se puede borrar, ya que contiene uno o mas servidores.")
                '    Else
                '        Try
                '            tvCompany.SelectedNode.Remove()
                '            dbSQL.transaccionInicia()
                '            dbSQL.fncDelete("company", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value), clSQL.opcion.no)
                '            dbSQL.transaccionTermina()
                '        Catch ex As Exception
                '            dbSQL.transaccionCancela()
                '        End Try
                '    End If
                'End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub menuEdita()
        Try
            tvCompany.AllowEdit = True
            tvCompany.SelectedNode.BeginEdit()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvCompany_Edited(sender As Object, e As TreeNodeEditedEventArgs) Handles tvCompany.Edited
        tvCompany.AllowEdit = False
    End Sub

    ''' <summary>
    ''' Mostramos el Menu en cada Nodo
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub tvCompany_MouseDown(sender As Object, e As MouseEventArgs) Handles tvCompany.MouseDown
        If e.Button = System.Windows.Forms.MouseButtons.Right Then

            If tvCompany.SelectedNode.Value.ToString.Length > 0 Then
                GeneraMeny()
                _IDparent = tvCompany.SelectedNode.Value
                _CompanyMeny.Show(tvCompany, e.Location)
            Else
                GeneraMeny(True)
                _CompanyMeny.Show(tvCompany, e.Location)
            End If

        End If
    End Sub

    ''' <summary>
    ''' Validamos Los datos ingresados
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub tvCompany_ValueValidating(sender As Object, e As TreeNodeValidatingEventArgs) Handles tvCompany.ValueValidating
        Try
            If e.NewValue Is Nothing Then
                e.Cancel = True
                tvCompany.AllowEdit = True
                e.Node.BeginEdit()
            Else
                Try
                    'Validamos si es Edicion o Nuevo
                    If IsDBNull(e.Node.Value) Then
                        'Nuevo
                        Dim varSQLCampos As String = String.Empty
                        Dim varSQLvalores As String = String.Empty
                        Dim varIdentity As Integer = 0

                        varSQLCampos = "comp_name, comp_stat, comp_id_parent"
                        varSQLvalores &= String.Format("'{0}', ", e.NewValue.ToString.ToUpper)
                        varSQLvalores &= String.Format("1, ")
                        varSQLvalores &= String.Format("{0} ", _IDparent)

                        dbSQL.transaccionInicia()
                        dbSQL.fncInsert("company", varSQLCampos, varSQLvalores, clSQL.opcion.no)
                        varIdentity = dbSQL.fncRetornaScopIdentity
                        dbSQL.transaccionTermina()

                        e.Node.Value = varIdentity
                    Else
                        'Editar
                        Dim varSQL As String = String.Empty
                        varSQL &= String.Format("comp_name = '{0}'", e.NewValue.ToString.ToUpper)

                        dbSQL.transaccionInicia()
                        dbSQL.fncUpdate("company", varSQL, String.Format("comp_id = {0}", e.Node.Value), e.Node.Value, clSQL.opcion.no)
                        dbSQL.transaccionTermina()
                    End If
                Catch ex As Exception
                    dbSQL.transaccionCancela()
                End Try
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
#End Region


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub FrmAddServer_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Public Sub execCargaGrupos()
        Try

            Dim varSQL As String = String.Empty
            Dim _DatatableGroup As New DataTable

            varSQL = "SELECT * FROM workgroup  ORDER BY wgr_name ASC"

            _DatatableGroup = dbSQL.fncSelect(varSQL)

            txtGrupo.AutoCompleteDataSource = _DatatableGroup
            txtGrupo.AutoCompleteDisplayMember = "wgr_name"
            txtGrupo.AutoCompleteValueMember = "wgr_id"
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaSistemas()
        Try
            Dim _DataTableOp As New DataTable
            Dim _Query As String = String.Empty

            _Query &= " SELECT "
            _Query &= " 		A.osys_id,"
            _Query &= " 		A.osys_name, "
            _Query &= " 		A.arc_id,"
            _Query &= " 		B.arc_name	"
            _Query &= " FROM	"
            _Query &= " 		operative_system A"
            _Query &= " 	LEFT OUTER JOIN"
            _Query &= " 		architecture B"
            _Query &= " 	ON"
            _Query &= " 		B.arc_id = A.arc_id"

            _DataTableOp = dbSQL.fncSelect(_Query)

            cmbSistemop.DataSource = _DataTableOp
            cmbSistemop.ValueMember = "osys_id"
            cmbSistemop.SelectedIndex = -1
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmAddServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _Company = dbSQL.fncObtieneDato("company", "comp_name", String.Format("comp_id = {0}", _IDCompany))
            execCargaGrupos()
            CargaCompanias()
            CargaSistemas()
            CargaProveedor()
            CargaResponsable()
            'If _Company.Length = 0 Then
            ' _Company = dbSQL.fncObtieneDato("server", "comp_id", String.Format("srv_id = {0}", _ID))

            'End If

            If _ID > 0 Then
                txtDesc.Text = _Descripction
                txtName.Text = _Name
                txtHostname.Text = _Hostname

                'Propuiedades para el inventario

                txtAdministrador.Text = _USer
                txtAdministrador.Tag = _USerID

                chkSecure.Checked = CBool(_Secure)
                chkMantenimiento.Checked = CBool(_Maintenance)

                dtpWarranty.Value = _Warranty

                txtProovedor.Text = _Provider

                txtQuetzales.Text = _valueq
                txtDolares.Text = _valueusd

                txtEncargado.Text = _Responsable

                'Fin propuedades para el inventario

                If _Stat Then
                    btnActivo.ToggleState = ToggleState.On
                Else
                    btnActivo.ToggleState = ToggleState.Off
                End If
                Me.Text = "Editar Servidor"

                'Validamos si es virtual o fisico
                If _FlagVirtual Then
                    rbtnVirtual.CheckState = CheckState.Checked
                Else
                    RadRadioButton2.CheckState = CheckState.Checked
                End If

                'Agregamos el sistema operativo
                cmbSistemop.Text = _SystemOs

                'Buscamos el Nodo
                Dim _Node As RadTreeNode() = tvCompany.FindNodes(_Company)
                If _Node.Length > 0 Then
                    _Node(0).Selected = True
                End If
                execCargaWorkGroup()
            End If
            _FlagfrmCarga = True
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaResponsable()
        Try
            Dim _DataTableResponsable As New DataTable
            _DataTableResponsable = dbSQL.fncSelect("SELECT DISTINCT(isnull(inv_responsable, '')) as inv_responsable FROM server")
            Dim _AutoComplite As New AutoCompleteStringCollection

            For Each row As DataRow In _DataTableResponsable.Rows
                _AutoComplite.Add(row.Item(0))
            Next

            txtEncargado.AutoCompleteCustomSource = _AutoComplite

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaProveedor()
        Try
            Dim _DataTableProvider As New DataTable
            _DataTableProvider = dbSQL.fncSelect("SELECT DISTINCT(isnull(srv_provider, '')) as srv_provider FROM server ")
            Dim _AutoCompliteProv As New AutoCompleteStringCollection

            For Each row As DataRow In _DataTableProvider.Rows
                _AutoCompliteProv.Add(row.Item(0))
            Next

            txtProovedor.AutoCompleteCustomSource = _AutoCompliteProv

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execCargaWorkGroup()
        Try
            Dim _Datatable As New DataTable
            Dim varSQL As String = String.Empty

            varSQL &= " SELECT "
            varSQL &= " 		A.wgrs_id, "
            varSQL &= " 		A.srv_id, "
            varSQL &= " 		A.wgr_id, "
            varSQL &= " 		B.wgr_name "
            varSQL &= " FROM "
            varSQL &= " 		workgroup_server A"
            varSQL &= " 	LEFT OUTER JOIN"
            varSQL &= " 		workgroup B"
            varSQL &= " 	ON"
            varSQL &= " 		A.wgr_id = B.wgr_id "
            varSQL &= String.Format(" WHERE srv_id = {0} ", _ID)

            _Datatable = dbSQL.fncSelect(varSQL)


            For Each _row As DataRow In _Datatable.Rows
                txtGrupo.Text &= _row("wgr_name") & ";"
            Next

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function fncValidaControles() As Boolean
        Try
            Dim _Flag As Boolean = True

            If txtName.Text.Length > 0 Then
                ErrorPro.SetError(txtName, "")
            Else
                ErrorPro.SetError(txtName, "Este campo es necesario")
                _Flag = False
            End If

            If txtGrupo.Text.Length > 0 Then
                For Each value As RadTokenizedTextItem In txtGrupo.Items
                    If value.Value Is Nothing Then
                        ErrorPro.SetError(txtGrupo, "Debes de seleccionar un grupo para este servidor")
                        _Flag = False
                    Else
                        ErrorPro.SetError(txtGrupo, "")
                    End If
                Next
            Else
                ErrorPro.SetError(txtGrupo, "Debes de seleccionar un grupo para este servidor")
                _Flag = False
            End If

            If txtDesc.Text.Length > 0 Then
                ErrorPro.SetError(txtDesc, "")
            Else
                ErrorPro.SetError(txtDesc, "Este campo es necesario")
                _Flag = False
            End If

            If txtHostname.Text.Length > 0 Then
                ErrorPro.SetError(txtHostname, "")
            Else
                ErrorPro.SetError(txtHostname, "Este campo es necesario")
                _Flag = False
            End If

            If txtAdministrador.Text.Length > 0 Then
                ErrorPro.SetError(txtAdministrador, "")
            Else
                ErrorPro.SetError(txtAdministrador, "Este campo es necesario")
                _Flag = False
            End If

            If txtProovedor.Text.Length > 0 Then
                ErrorPro.SetError(txtProovedor, "")
            Else
                ErrorPro.SetError(txtProovedor, "Este campo es necesario")
                _Flag = False
            End If

            If txtEncargado.Text.Length > 0 Then
                ErrorPro.SetError(txtEncargado, "")
            Else
                ErrorPro.SetError(txtEncargado, "Este campo es necesario")
                _Flag = False
            End If

            Return _Flag
        Catch ex As Exception
            Return False
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Private Sub execGraba()
        Try
            If fncValidaControles() Then
                Dim varSQLCampo As String = String.Empty
                Dim varSQLvalores As String = String.Empty
                varSQLCampo = "srv_name, srv_hostname, "


                varSQLvalores = String.Format("'{0}', ", txtName.Text)
                varSQLvalores &= String.Format("'{0}', ", txtHostname.Text)

                If txtDesc.Text.Length > 0 Then
                    varSQLCampo &= "srv_desc, "
                    varSQLvalores &= String.Format("'{0}', ", txtDesc.Text)
                End If

                varSQLCampo &= "srv_date, srv_stat, comp_id"

                varSQLvalores &= String.Format("GETDATE(), ")
                If btnActivo.ToggleState = ToggleState.On Then
                    varSQLvalores &= String.Format("1, ")
                Else
                    varSQLvalores &= String.Format("0, ")
                End If

                varSQLvalores &= String.Format("{0} ", _IDCompany)

                ''Nuevo valores para el inventario
                'Adminstrador de sistemas encargado
                If txtAdministrador.Text.Length > 0 Then
                    varSQLCampo &= String.Format(", usu_id")
                    varSQLvalores &= String.Format(", {0}", CInt(txtAdministrador.Tag))
                End If

                'Fecha de vencimiento de la garantia
                varSQLCampo &= String.Format(", srv_warranty")
                varSQLvalores &= String.Format(", '{0}'", dtpWarranty.Value.ToString("dd/MM/yyyy HH:mm:ss"))

                'Nombre del proveedor
                If txtProovedor.Text.Length > 0 Then
                    varSQLCampo &= String.Format(", srv_provider")
                    varSQLvalores &= String.Format(", '{0}'", txtProovedor.Text)

                End If
                'Srv_secure
                varSQLCampo &= String.Format(", srv_secure")
                varSQLvalores &= String.Format(", '{0}'", CInt(chkSecure.Checked))

                'Srv_maintenance
                varSQLCampo &= String.Format(", srv_maintenance")
                varSQLvalores &= String.Format(", '{0}'", CInt(chkMantenimiento.Checked))

                'Nombre del responsable
                If txtEncargado.Text.Length > 0 Then
                    varSQLCampo &= String.Format(", inv_responsable")
                    varSQLvalores &= String.Format(", '{0}'", txtEncargado.Text)
                End If

                'Valor en quetzales
                If CInt(txtQuetzales.Text) > 0 Then
                    varSQLCampo &= String.Format(", inv_valueq")
                    varSQLvalores &= String.Format(", '{0}'", txtQuetzales.Text)
                End If

                'Valor en dorales
                If CInt(txtDolares.Text) > 0 Then
                    varSQLCampo &= String.Format(", inv_valueusd")
                    varSQLvalores &= String.Format(", '{0}'", txtDolares.Text)
                End If
                ''Fin de nuevos valores para el inventario

                dbSQL.transaccionInicia()
                    dbSQL.fncInsert("server", varSQLCampo, varSQLvalores, clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    _flagCarga = True
                    Me.Close()
                End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execActualiza()
        Try
            If fncValidaControles() Then
                Dim varSQL As String = String.Empty
                varSQL = String.Format("srv_name = '{0}', ", txtName.Text)
                varSQL &= String.Format("srv_hostname = '{0}', ", txtHostname.Text)

                If txtDesc.Text.Length > 0 Then
                    varSQL &= String.Format("srv_Desc = '{0}', ", txtDesc.Text)
                End If

                varSQL &= String.Format("srv_date = getdate(), ")

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQL &= String.Format("srv_stat = 1, ")
                Else
                    varSQL &= String.Format("srv_stat = 0, ")
                End If

                varSQL &= String.Format("comp_id = '{0}',  ", tvCompany.SelectedNode.Value)

                If rbtnVirtual.CheckState = CheckState.Checked Then
                    varSQL &= String.Format("srv_virtual = 1, ")
                Else
                    varSQL &= String.Format("srv_virtual = 0, ")
                End If

                varSQL &= String.Format("osys_id = '{0}' ", cmbSistemop.SelectedValue)

                ''Nuevo valores para el inventario
                'Adminstrador de sistemas encargado
                If txtAdministrador.Text.Length > 0 Then
                    varSQL &= String.Format(", usu_id = '{0}'", CInt(txtAdministrador.Tag))
                End If

                'Fecha de vencimiento de la garantia
                varSQL &= String.Format(", srv_warranty = '{0}'", dtpWarranty.Value.ToString("dd/MM/yyyy HH:mm:ss"))

                'Nombre del proveedor
                If txtProovedor.Text.Length > 0 Then
                    varSQL &= String.Format(", srv_provider = '{0}'", txtProovedor.Text)
                End If

                'Srv_secure
                varSQL &= String.Format(", srv_secure= '{0}'", chkSecure.Checked)

                'Srv_maintenance
                varSQL &= String.Format(", srv_maintenance = '{0}'", chkMantenimiento.Checked)

                'Nombre del responsable
                If txtEncargado.Text.Length > 0 Then
                    varSQL &= String.Format(", inv_responsable =  '{0}'", txtEncargado.Text)
                End If

                'Valor en quetzales
                If txtQuetzales.Text.Length > 0 Then
                    varSQL &= String.Format(", inv_valueq = '{0}'", txtQuetzales.Text.ToString.Replace("Q", "").Replace(",", ""))
                End If

                'Valor en dorales
                If txtDolares.Text.Length > 0 Then
                    varSQL &= String.Format(", inv_valueusd = '{0}'", txtDolares.Text.ToString.Replace("$", "").Replace(",", ""))
                End If
                ''Fin de nuevos valores para el inventario



                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("server", varSQL, String.Format("srv_id = {0}", _ID), _ID, clSQL.opcion.no)

                'Elimina los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    dbSQL.fncDelete("workgroup_server", "srv_id = " & _ID, clSQL.opcion.no)
                End If

                'Graba los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    For Each value As RadTokenizedTextItem In txtGrupo.Items
                        dbSQL.fncSqlInsertDetalle("workgroup_server", "srv_id, wgr_id", _ID & ", " & value.Value)
                    Next
                End If

                dbSQL.fncInsertDetalle(clSQL.opcion.no)

                dbSQL.transaccionTermina()
                _flagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnActivo_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles btnActivo.ToggleStateChanged
        If Not (btnActivo.ToggleState = ToggleState.On) Then
            btnActivo.Image = My.Resources.server_disable16x16
            btnActivo.Text = "Inactivo"
        Else
            btnActivo.Image = My.Resources.server16x16
            btnActivo.Text = "Activo"
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If _ID > 0 Then
            execActualiza()
        Else
            execGraba()
        End If
    End Sub

    Private Sub txtGrupo_TokenValidating(sender As Object, e As TokenValidatingEventArgs) Handles txtGrupo.TokenValidating
        For Each item As RadTokenizedTextItem In txtGrupo.Items
            If item.Text = e.Text Then
                'If RadMessageBox.Show("Should I create duplicate item: " + e.Text, "Action needed", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.No Then
                e.IsValidToken = False
                'End If
                Exit For
            End If
        Next

    End Sub

    Private Sub RadCheckBox2_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles chkSecure.ToggleStateChanged

    End Sub

    Private Sub txtSearchUser_Click(sender As Object, e As EventArgs) Handles txtSearchUser.Click
        Try
            Dim _frmUser As New FrmUsers
            _frmUser.SelectUser = True
            _frmUser.ShowDialog(Me)
            txtAdministrador.Text = _frmUser.NameUser
            txtAdministrador.Tag = _frmUser.IDUser
            _frmUser.Dispose()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class
