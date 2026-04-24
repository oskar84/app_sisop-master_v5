Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.Enumerations
Imports Telerik.WinControls
Imports System.Runtime.InteropServices
Imports System

Public Class FrmAccounts
    Private _DataTableServer As New DataTable
    Private _DataTableNetwork As New DataTable
    Private _DataTableAccount As New DataTable
    Private _IDparent As Integer = 0

    Private Sub FrmAccounts_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmAccounts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Ocultamos las opciones avanzadas de las commandbar
        CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        CommandBarStripElement2.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        CommandBarStripElement3.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        CommandBarStripElement4.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        'Modo de Edicion
        tvCompany.TreeViewElement.EditMode = TreeNodeEditMode.Text
        '
        dtgServer.AutoGenerateColumns = False
        dtgServer.MasterTemplate.AllowColumnChooser = False
        dtgServer.EnableAlternatingRowColor = True
        dtgAccount.EnableAlternatingRowColor = True
        dtgNetwork.EnableAlternatingRowColor = True

        'Colocamos que el lenguaje es en español
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        dtgAccount.Columns("mostrar").Width = 25
        dtgAccount.Columns("conectar").Width = 25
        dtgServer.AutoGenerateColumns = False
        CargaCompanias()

        DocumentTabStrip5.ShowItemCloseButton = False
        DocumentTabStrip5.ShowItemPinButton = False
        DocumentTabStrip5.ShowItemToolTips = False
    End Sub

#Region "Company"
    Private _CompanyMeny As RadContextMenu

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
                RadMessageBox.SetThemeName(G_THEME_NAME)
                Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar esta division?", "Elimar Division", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                If ds = System.Windows.Forms.DialogResult.Yes Then
                    Dim varFlag As Boolean = True
                    varFlag = dbSQL.fncRegistroExiste("srv_id", "server", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value))
                    If varFlag Then
                        dbSQL.Mensaje("No se puede borrar, ya que contiene uno o mas servidores.")
                    Else
                        Try

                            dbSQL.transaccionInicia()
                            dbSQL.fncDelete("company", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value), clSQL.opcion.no)
                            dbSQL.transaccionTermina()
                            tvCompany.SelectedNode.Remove()
                        Catch ex As Exception
                            dbSQL.transaccionCancela()
                            dbSQL.Mensaje(ex)
                        End Try
                    End If
                End If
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

    'Private Sub tvCompany_DragEnter(sender As Object, e As DragEventArgs) Handles tvCompany.DragEnter
    '    Try
    '        If e.Data.GetDataPresent(DataFormats.Text) Then
    '            e.Effect = DragDropEffects.Copy
    '        Else
    '            e.Effect = DragDropEffects.None
    '        End If
    '    Catch ex As Exception
    '        dbSQL.Mensaje(ex)
    '    End Try 
    'End Sub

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
        Try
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
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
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

    Private Sub execCambiaParent(ByVal _IDParent As Integer, ByVal _IDsrv As Integer)
        Try
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("server", String.Format("comp_id = {0}", _IDParent), String.Format("srv_id = {0}", _IDsrv), _IDsrv, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            CargaServidores(tvCompany.SelectedNode.Value)
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Sub NuevoAll()
        Try

            Dim _frmAddServerAll As New FrmAddServerAll
            _frmAddServerAll.ShowDialog(Me)
            If _frmAddServerAll.FlagCarga Then
                CargaCompanias()

                Dim _Node As RadTreeNode() = tvCompany.FindNodes(_frmAddServerAll.Company)
                If _Node.Length > 0 Then
                    _Node(0).Selected = True
                End If



                If Not tvCompany.SelectedNodes.Count = 0 Then
                    CargaServidores(tvCompany.SelectedNode.Value)
                End If

            End If
            _frmAddServerAll.Dispose()
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execCargaWorkGroup(ByVal _IDServer As Integer)
        Try
            Dim varSrvWorkGroup As String = String.Empty

            Dim varSQL As String = String.Empty
            varSQL &= "SELECT ISNULL(( "
            varSQL &= "		   SELECT "
            varSQL &= "           		B.wgr_name + ';' "
            varSQL &= "           FROM "
            varSQL &= "           		workgroup_server A "
            varSQL &= "           	LEFT OUTER JOIN "
            varSQL &= "           		workgroup B "
            varSQL &= "           	ON "
            varSQL &= "           		A.wgr_id = B.wgr_id "
            varSQL &= "           	WHERE srv_id = " & _IDServer
            varSQL &= "For XML PATH ('')), '') as encontrado "

            varSrvWorkGroup = dbSQL.fncRetornaValor(varSQL)

            If varSrvWorkGroup.Length = 0 Then
                btnShowPass.Enabled = False
                dtgAccount.Columns("mostrar").VisibleInColumnChooser = False
                dtgAccount.Columns("mostrar").AllowHide = True
                dtgAccount.Columns("mostrar").IsVisible = False
            Else
                Dim _String As String() = Split(varSrvWorkGroup, ";")
                Dim _GString As String() = Split(G_USER_WORKGROUP, ";")
                Dim _Flag As Boolean = False

                For Each _x As String In _String
                    If _x.Length > 0 Then
                        For Each _y As String In _GString
                            If _y.Length > 0 Then
                                If _x = _y Then
                                    _Flag = True
                                    Exit For
                                End If
                            End If
                        Next
                    End If
                Next

                If _Flag Then
                    'btnShowPass.Enabled = True
                    dtgAccount.Columns("mostrar").IsVisible = True

                    btnEditIp.Visibility = ElementVisibility.Visible
                    btnAddIp.Visibility = ElementVisibility.Visible
                    btnDeleteIp.Visibility = ElementVisibility.Visible
                    btnUserAdd.Visibility = ElementVisibility.Visible
                    btnUserEdit.Visibility = ElementVisibility.Visible
                    btnUserAdd.Visibility = ElementVisibility.Visible
                    btnUserDelete.Visibility = ElementVisibility.Visible
                    btnEditServer.Visibility = ElementVisibility.Visible
                    btnDeleteServer.Visibility = ElementVisibility.Visible
                Else
                    'btnShowPass.Enabled = False
                    dtgAccount.Columns("mostrar").VisibleInColumnChooser = False
                    dtgAccount.Columns("mostrar").AllowHide = True
                    dtgAccount.Columns("mostrar").IsVisible = False
                    btnEditIp.Visibility = ElementVisibility.Collapsed
                    btnAddIp.Visibility = ElementVisibility.Collapsed
                    btnDeleteIp.Visibility = ElementVisibility.Collapsed
                    btnUserAdd.Visibility = ElementVisibility.Collapsed
                    btnUserEdit.Visibility = ElementVisibility.Collapsed
                    btnUserAdd.Visibility = ElementVisibility.Collapsed
                    btnUserDelete.Visibility = ElementVisibility.Collapsed
                    btnEditServer.Visibility = ElementVisibility.Collapsed
                    btnDeleteServer.Visibility = ElementVisibility.Collapsed
                End If

            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaCompanias()
        Try
            Dim varSQl As String = String.Empty
            Dim _DataTableCompany As New DataTable
            varSQl = String.Format("SELECT * FROM company ORDER BY comp_name ASC")
            _DataTableCompany = dbSQL.fncSelect(varSQl)

            If tvCompany.SelectedNodes.Count > 0 Then
                tvCompany.SelectedNode.Selected = False
            End If

            tvCompany.DataSource = _DataTableCompany

            tvCompany.DisplayMember = "comp_name"
            tvCompany.ValueMember = "comp_id"
            tvCompany.ParentMember = "comp_id_parent"
            tvCompany.ChildMember = "comp_id"


        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Cargar los servidores
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaServidores(ByVal _Parent As Integer)
        Try
            Dim varSQL As String = String.Empty

            varSQL &= String.Format(" SELECT ")
            varSQL &= String.Format(" 		A.*, ")
            varSQL &= String.Format(" 		B.osys_name, ")
            varSQL &= String.Format(" 		B.osys_rdesktop, ")
            varSQL &= String.Format(" 		B.osys_fileshare, ")
            varSQL &= String.Format(" 		B.osys_terminal, ")
            varSQL &= String.Format(" 		B.osys_sftp, ")
            varSQL &= String.Format(" 		C.arc_name ")
            varSQL &= String.Format(" FROM ")
            varSQL &= String.Format(" 		server A ")
            varSQL &= String.Format(" 	LEFT OUTER JOIN ")
            varSQL &= String.Format(" 		operative_system B ")
            varSQL &= String.Format(" 	ON ")
            varSQL &= String.Format(" 		B.osys_id = A.osys_id ")
            varSQL &= String.Format(" 	LEFT OUTER JOIN ")
            varSQL &= String.Format(" 		architecture C ")
            varSQL &= String.Format(" 	ON ")
            varSQL &= String.Format(" 		C.arc_id = B.arc_id ")
            varSQL &= String.Format(" WHERE ")
            varSQL &= String.Format(" 		A.comp_id = {0} ", _Parent)
            varSQL &= String.Format(" ORDER BY B.osys_name DESC")
           

            'varSQL = String.Format("SELECT * FROM server WHERE comp_id = {0}", _Parent)
            _DataTableServer = dbSQL.fncSelect(varSQL)
            dtgServer.DataSource = _DataTableServer
            dtgServer.Focus()
            If _DataTableServer.Rows.Count = 0 Then
                _DataTableNetwork.Clear()
                _DataTableAccount.Clear()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Cargar un servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaServidoresstr(ByVal _IDServer As String)
        Try
            Dim varSQL As String = String.Empty
           
            varSQL &= String.Format(" SELECT ")
            varSQL &= String.Format(" 		A.*, ")
            varSQL &= String.Format(" 		B.osys_name, ")
            varSQL &= String.Format(" 		B.osys_rdesktop, ")
            varSQL &= String.Format(" 		B.osys_fileshare, ")
            varSQL &= String.Format(" 		B.osys_terminal, ")
            varSQL &= String.Format(" 		B.osys_sftp, ")
            varSQL &= String.Format(" 		C.arc_name ")
            varSQL &= String.Format(" FROM ")
            varSQL &= String.Format(" 		server A ")
            varSQL &= String.Format(" 	LEFT OUTER JOIN ")
            varSQL &= String.Format(" 		operative_system B ")
            varSQL &= String.Format(" 	ON ")
            varSQL &= String.Format(" 		B.osys_id = A.osys_id ")
            varSQL &= String.Format(" 	LEFT OUTER JOIN ")
            varSQL &= String.Format(" 		architecture C ")
            varSQL &= String.Format(" 	ON ")
            varSQL &= String.Format(" 		C.arc_id = B.arc_id ")
            varSQL &= String.Format(" WHERE ")
            varSQL &= String.Format(" 		A.srv_id = {0} ", CInt(_IDServer))

            _DataTableServer = dbSQL.fncSelect(varSQL)
            dtgServer.DataSource = _DataTableServer
            dtgServer.Focus()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para buscar un servidor por nombre
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <remarks></remarks>
    Private Sub BuscaServer(ByVal _Name As String)
        Try
            Dim varSQL As String = String.Empty
            varSQL &= String.Format("SELECT ")
            varSQL &= String.Format("		A.*, ")
            varSQL &= String.Format("		D.usu_name, ")
            varSQL &= String.Format("		B.osys_name, ")
            varSQL &= String.Format("		B.osys_rdesktop, ")
            varSQL &= String.Format("		B.osys_fileshare, ")
            varSQL &= String.Format("		B.osys_terminal, ")
            varSQL &= String.Format("		B.osys_sftp, ")
            varSQL &= String.Format("		C.arc_name ")
            varSQL &= String.Format("FROM ")
            varSQL &= String.Format("		server A  ")
            varSQL &= String.Format("	LEFT OUTER JOIN ")
            varSQL &= String.Format("		operative_system B ")
            varSQL &= String.Format("	ON ")
            varSQL &= String.Format("		B.osys_id = A.osys_id ")
            varSQL &= String.Format("	LEFT OUTER JOIN ")
            varSQL &= String.Format("		architecture C ")
            varSQL &= String.Format("	ON ")
            varSQL &= String.Format("		C.arc_id = B.arc_id ")
            varSQL &= String.Format("	LEFT OUTER JOIN ")
            varSQL &= String.Format("		usuario D ")
            varSQL &= String.Format("	ON ")
            varSQL &= String.Format("		D.usu_id = A.usu_id ")
            varSQL &= String.Format(" WHERE ")
            varSQL &= String.Format(" 		A.srv_name LIKE '%{0}%' ", _Name)
            varSQL &= String.Format(" 		OR A.srv_hostname LIKE '%{0}%' ", _Name)
            varSQL &= String.Format(" 		OR A.srv_desc LIKE '%{0}%' ", _Name)
            varSQL &= String.Format(" 		OR B.osys_name LIKE '%{0}%' ", _Name)
            varSQL &= String.Format(" 		OR C.arc_name LIKE '%{0}%' ", _Name)
            _DataTableServer = dbSQL.fncSelect(varSQL)
            dtgServer.DataSource = _DataTableServer
            btnDataBaseSearchIp.ToggleState = ToggleState.Off
            'dtgServer.Focus()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar las direcciones IP luego que se selecciono un servidor
    ''' </summary>
    ''' <param name="_Server"></param>
    ''' <remarks></remarks>
    Private Sub cargaNetworks(ByVal _Server As Integer)
        Try
            Dim varSQl As String = String.Empty
            varSQl = String.Format("SELECT * FROM network WHERE srv_id ={0}", _Server)
            _DataTableNetwork = dbSQL.fncSelect(varSQl)
            dtgNetwork.DataSource = _DataTableNetwork
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub cargaNetworksSearch(ByVal _IP As String)
        Try
            Dim varSQl As String = String.Empty
            If _IP.Length > 0 Then
                If Not String.IsNullOrWhiteSpace(_IP) Then
                    varSQl = String.Format("SELECT * FROM network WHERE net_ip LIKE '%{0}%' OR net_nat LIKE '%{0}%'", _IP)
                    _DataTableNetwork = dbSQL.fncSelect(varSQl)
                    dtgNetwork.DataSource = _DataTableNetwork
                Else
                    _DataTableNetwork.Clear()
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar los accesos para un servidor especifico
    ''' </summary>
    ''' <param name="_Server"></param>
    ''' <remarks></remarks>
    Private Sub cargaAccount(ByVal _Server As Integer)
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("SELECT *, '••••••••••••••••' as password FROM account WHERE srv_id = {0}", _Server)
            _DataTableAccount = dbSQL.fncSelect(varSQL)
            dtgAccount.DataSource = _DataTableAccount
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Cargar los accesos del cuadro de busqueda
    ''' </summary>
    ''' <param name="_User"></param>
    ''' <remarks></remarks>
    Private Sub cargaAccountString(ByVal _User As String)
        Try
            Dim varSQL As String = String.Empty
            If _User.Length = 0 Then
                varSQL = String.Format("SELECT *, '••••••••••••••••' as password FROM account WHERE acc_name LIKE '{0}' OR acc_domain LIKE '{0}'", _User)
            Else
                varSQL = String.Format("SELECT *, '••••••••••••••••' as password FROM account WHERE acc_name LIKE '%{0}%' OR acc_domain LIKE '%{0}%'", _User)
            End If

            _DataTableAccount = dbSQL.fncSelect(varSQL)
            dtgAccount.DataSource = _DataTableAccount
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

 

    Private Sub execSeleccionaCompany(ByVal _IDCompany As Integer)
        Try
            Dim _Company As String = dbSQL.fncObtieneDato("company", "comp_name", String.Format("comp_id = {0}", _IDCompany))
            'Buscamos el Nodo
            Dim _Node As RadTreeNode() = tvCompany.FindNodes(_Company)
            If _Node.Length > 0 Then
                _Node(0).Selected = True
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgAccount_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles dtgAccount.CellFormatting
        Try
        Dim cmdCell As GridCommandCellElement = TryCast(e.CellElement, GridCommandCellElement)

        If cmdCell IsNot Nothing Then
            cmdCell.CommandButton.ImageAlignment = ContentAlignment.MiddleCenter
                If e.CellElement.ColumnInfo.Name = "conectar" Then
                    If _DataTableServer.Rows.Count > 0 Then
                        If Not IsDBNull(dtgServer.CurrentRow.Cells("osys_rdesktop").Value) Then
                            If dtgServer.CurrentRow.Cells("osys_rdesktop").Value Then
                                cmdCell.CommandButton.Image = My.Resources.computers_network16x16
                            Else
                                cmdCell.CommandButton.Image = My.Resources.console16x16
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    Private Sub dtgAccount_CommandCellClick(sender As Object, e As EventArgs) Handles dtgAccount.CommandCellClick
        Try
            'Accion para mostrar el password dentro del datagrid
            If dtgAccount.CurrentColumn.Name = "mostrar" Then

                If dtgAccount.CurrentRow.Cells("mostrar").Tag = 1 Then
                    'Ocultar Password
                    dtgAccount.CurrentRow.Cells("password").Value = "••••••••••••••••"
                    TimerPass.Enabled = False
                    progressbarPass.Value1 = 0
                    dtgAccount.CurrentRow.Cells("mostrar").Tag = 0
                Else
                    'Mostrar Password
                    Dim text As String = dtgAccount.CurrentRow.Cells("acc_pass").Value
                    dtgAccount.CurrentRow.Cells("password").Value = dbEncrypt.Decrypt(text)
                    progressbarPass.Value1 = 0
                    TimerPass.Enabled = True
                    dtgAccount.CurrentRow.Cells("mostrar").Tag = 1
                End If

            End If

            'Metodo para ingresar por fileshare a los servidores remotos
            If dtgAccount.CurrentColumn.Name = "fileshare" Then

                Dim domain, username, passwordStr As String
                Dim password As New Security.SecureString
                Dim command As New Process

                If IsDBNull(dtgAccount.CurrentRow.Cells("acc_domain").Value) Then
                    domain = ".\"
                    username = dtgAccount.CurrentRow.Cells("acc_name").Value
                Else
                    domain = dtgAccount.CurrentRow.Cells("acc_domain").Value
                    username = dtgAccount.CurrentRow.Cells("acc_name").Value
                End If

                passwordStr = dbEncrypt.Decrypt(dtgAccount.CurrentRow.Cells("acc_pass").Value)

                Dim impersonator As New AliasAccount(username, passwordStr)

                For Each c As Char In passwordStr.ToCharArray
                    password.AppendChar(c)
                Next


                command.StartInfo.FileName = "explorer.exe"

                If IsDBNull(dtgNetwork.CurrentRow.Cells("net_nat").Value) Then
                    command.StartInfo.Arguments = "\\" & dtgNetwork.CurrentRow.Cells("net_ip").Value
                Else
                    If dtgNetwork.CurrentRow.Cells("net_nat").Value.ToString.Length > 7 Then
                        command.StartInfo.Arguments = "\\" & dtgNetwork.CurrentRow.Cells("net_nat").Value
                    Else
                        command.StartInfo.Arguments = "\\" & dtgNetwork.CurrentRow.Cells("net_ip").Value
                    End If

                End If


                command.StartInfo.UserName = username
                command.StartInfo.Password = password
                command.StartInfo.Domain = domain
                command.StartInfo.Verb = "open"
                command.StartInfo.UseShellExecute = False

                impersonator.BeginImpersonation()
                command.Start()
                impersonator.EndImpersonation()
            End If

            'Accion para conectarse por medio de escritorio remoto o consola
            If dtgAccount.CurrentColumn.Name = "conectar" Or dtgAccount.CurrentColumn.Name = "conectartmp" Then
                Dim _ID As Integer
                Dim _server As String
                Dim _idIP As Integer
                Dim _IP As String
                Dim _idAccount As Integer
                Dim _userlog As String
                Dim _pass As String


                _ID = dtgServer.CurrentRow.Cells("srv_id").Value
                _server = dtgServer.CurrentRow.Cells("srv_name").Value
                _idIP = dtgNetwork.CurrentRow.Cells("net_id").Value

                If IsDBNull(dtgNetwork.CurrentRow.Cells("net_nat").Value) Then
                    _IP = dtgNetwork.CurrentRow.Cells("net_ip").Value
                Else
                    If dtgNetwork.CurrentRow.Cells("net_nat").Value.ToString.Length > 7 Then
                        _IP = dtgNetwork.CurrentRow.Cells("net_nat").Value
                    Else
                        _IP = dtgNetwork.CurrentRow.Cells("net_ip").Value
                    End If

                End If

                _idAccount = dtgAccount.CurrentRow.Cells("acc_id").Value

                If IsDBNull(dtgAccount.CurrentRow.Cells("acc_domain").Value) Then
                    '_userlog = "dd\" & dtgAccount.CurrentRow.Cells("acc_name").Value
                    _userlog = dtgAccount.CurrentRow.Cells("acc_name").Value
                Else
                    If dtgAccount.CurrentRow.Cells("acc_domain").Value.ToString.Length > 0 Then
                        _userlog = dtgAccount.CurrentRow.Cells("acc_domain").Value & "\" & dtgAccount.CurrentRow.Cells("acc_name").Value
                    Else
                        _userlog = dtgAccount.CurrentRow.Cells("acc_name").Value
                    End If
                    End If

                    _pass = dtgAccount.CurrentRow.Cells("acc_pass").Value

                    'FrmTerminalServerADM.Show()
                    frmRPDAdm.Show()
                If G_FILE_RDP_NAME_XML.Length > 0 Then
                    'Validamos si el sistema es linux o windows
                    If dtgServer.CurrentRow.Cells("osys_rdesktop").Value Then
                        'Si es Windows mandamos un false
                        'FrmTerminalServerADM.AddServer(_ID, _server, _IP, _userlog, _pass, False)
                        If dtgAccount.CurrentColumn.Name = "conectar" Then
                            frmRPDAdm.AddServer(_ID, _server, _IP, _userlog, _pass, False)
                        Else
                            frmRPDAdm.AddServerTmp(_ID, _server, _IP, _userlog, _pass, False)
                        End If
                    Else
                        'Si es linux mandamos un true
                        If dtgAccount.CurrentColumn.Name = "conectar" Then
                            frmRPDAdm.AddServer(_ID, _server, _IP, _userlog, _pass, True)
                        Else
                            frmRPDAdm.AddServerTmp(_ID, _server, _IP, _userlog, _pass, True)
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub TimerPass_Tick(sender As Object, e As EventArgs) Handles TimerPass.Tick
        progressbarPass.Value1 += 5
        If progressbarPass.Value1 = 100 Then
            For Each _row As GridViewRowInfo In dtgAccount.Rows
                _row.Cells("password").Value = "••••••••••••••••"
                _row.Cells("mostrar").Tag = 0
            Next
            TimerPass.Enabled = False
            progressbarPass.Value1 = 0
        End If
    End Sub

    Private Sub btnShowPass_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles btnShowPass.ToggleStateChanged
        If Not (btnShowPass.ToggleState = ToggleState.On) Then
            btnShowPass.Image = My.Resources.eye16x16
            'Ocultamos Los password
            For Each _row As GridViewRowInfo In dtgAccount.Rows
                _row.Cells("password").Value = "••••••••••••••••"
                TimerPass.Enabled = False
                progressbarPass.Value1 = 0
            Next
        Else
            btnShowPass.Image = My.Resources.eyeopen16x16
            'Mostramos todos los password
            For Each _row As GridViewRowInfo In dtgAccount.Rows
                _row.Cells("password").Value = dbEncrypt.Decrypt(_row.Cells("acc_pass").Value)
            Next
        End If
    End Sub

    Public Sub btnUserAdd_Click(sender As Object, e As EventArgs) Handles btnUserAdd.Click
        AddUser()
    End Sub

    Public Sub Save()
        MsgBox("In the Save method of " & Me.Name)
    End Sub

    Public Sub AddUser()
        Try
            If dtgServer.Rows.Count > 0 Then
                Dim _frmAddAccount As New FrmAddAcount
                _frmAddAccount.idServer = Me.dtgServer.CurrentRow.Cells("srv_id").Value
                _frmAddAccount.ShowDialog(Me)
                If _frmAddAccount.flagCarga Then
                    cargaAccount(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
                _frmAddAccount.Dispose()
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnUserEdit_Click(sender As Object, e As EventArgs) Handles btnUserEdit.Click
        Try
            If dtgAccount.Rows.Count > 0 Then
                Dim _frmAddAccount As New FrmAddAcount

                _frmAddAccount.idServer = dtgServer.CurrentRow.Cells("srv_id").Value
                _frmAddAccount.idUser = dtgAccount.CurrentRow.Cells("acc_id").Value
                If Not IsDBNull(dtgAccount.CurrentRow.Cells("acc_name").Value) Then
                    _frmAddAccount.nameUser = dtgAccount.CurrentRow.Cells("acc_name").Value
                Else
                    _frmAddAccount.nameUser = ""
                End If
                If Not IsDBNull(dtgAccount.CurrentRow.Cells("acc_domain").Value) Then
                    _frmAddAccount.domainUser = dtgAccount.CurrentRow.Cells("acc_domain").Value
                Else
                    _frmAddAccount.domainUser = ""
                End If
                _frmAddAccount.userstat = dtgAccount.CurrentRow.Cells("acc_stat").Value

                _frmAddAccount.ShowDialog(Me)

                If _frmAddAccount.flagCarga Then
                    cargaAccount(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
                _frmAddAccount.Dispose()
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnUserDelete_Click(sender As Object, e As EventArgs) Handles btnUserDelete.Click
        Try
            If dtgAccount.Rows.Count > 0 Then
                RadMessageBox.SetThemeName(G_THEME_NAME)
                Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar este usuario?", "Elimar Usuario", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                If ds = System.Windows.Forms.DialogResult.Yes Then
                    dbSQL.transaccionInicia()
                    dbSQL.fncDelete("account", String.Format("acc_id = {0}", dtgAccount.CurrentRow.Cells("acc_id").Value), clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    cargaAccount(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnAddIp_Click(sender As Object, e As EventArgs) Handles btnAddIp.Click
        AddNetwork()
    End Sub

    Public Sub AddNetwork()
        Try
            If dtgServer.Rows.Count > 0 Then
                Dim _frmAddNetwork As New FrmAddNetwork
                _frmAddNetwork.networkIDServer = dtgServer.CurrentRow.Cells("srv_id").Value
                _frmAddNetwork.ShowDialog(Me)
                If _frmAddNetwork.flagCarga Then
                    cargaNetworks(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
                _frmAddNetwork.Dispose()
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    Private Sub btnDeleteIp_Click(sender As Object, e As EventArgs) Handles btnDeleteIp.Click
        Try
            If dtgNetwork.Rows.Count > 0 Then
                RadMessageBox.SetThemeName(G_THEME_NAME)
                Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar este enlace?", "Elimar Enlace", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                If ds = System.Windows.Forms.DialogResult.Yes Then
                    dbSQL.transaccionInicia()
                    dbSQL.fncDelete("network", String.Format("net_id = {0}", dtgNetwork.CurrentRow.Cells("net_id").Value), clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    cargaNetworks(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnEditIp_Click(sender As Object, e As EventArgs) Handles btnEditIp.Click
        Try
            If dtgNetwork.SelectedRows.Count > 0 Then
                Dim _FrmAddNetwork As New FrmAddNetwork

                _FrmAddNetwork.networkIDServer = dtgServer.CurrentRow.Cells("srv_id").Value
                _FrmAddNetwork.networkID = dtgNetwork.CurrentRow.Cells("net_id").Value
                _FrmAddNetwork.networkIP = dtgNetwork.CurrentRow.Cells("net_ip").Value

                If Not IsDBNull(dtgNetwork.CurrentRow.Cells("net_nat").Value) Then
                    _FrmAddNetwork.networkNAT = dtgNetwork.CurrentRow.Cells("net_nat").Value
                Else
                    _FrmAddNetwork.networkNAT = ""
                End If

                _FrmAddNetwork.networkStat = dtgNetwork.CurrentRow.Cells("net_stat").Value

                _FrmAddNetwork.ShowDialog(Me)

                If _FrmAddNetwork.flagCarga Then
                    cargaNetworks(dtgServer.CurrentRow.Cells("srv_id").Value)
                End If
                _FrmAddNetwork.Dispose()
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub txtBuscaIp_TextChanged(sender As Object, e As EventArgs) Handles txtBuscaIp.TextChanged
        Try
            'Lo cambie pera revisar que sea mas facil la busqueda por IP 
            'Borrar al confirmar que si funciono el otro
            'If Not btnDataBaseSearchIp.ToggleState = ToggleState.On Then
            '    If txtBuscaIp.Text.Length > 0 Then
            '        If _DataTableNetwork.Rows.Count > 0 Then
            '            _DataTableNetwork.DefaultView.RowFilter = String.Format("net_ip LIKE '%{0}%' OR net_nat LIKE '%{0}%'", txtBuscaIp.Text)
            '        End If
            '    Else
            '        _DataTableNetwork.DefaultView.RowFilter = ""
            '    End If
            'Else
            '    cargaNetworksSearch(txtBuscaIp.Text)
            'End If


            _DataTableAccount.Clear()
            _DataTableServer.Clear()

            cargaNetworksSearch(txtBuscaIp.Text)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub txtBuscarUser_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarUser.TextChanged
        Try

            'Busqueda de usuarios, funciona pero no esta habilitada
            'cargaAccount(txtBuscarUser.Text)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
    Private Sub txtBuscaServer_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscaServer.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtBuscaServer.Text.Length > 0 Then
                BuscaServer(txtBuscaServer.Text)
            End If
        End If
    End Sub

    Private Sub txtBuscaServer_TextChanged(sender As Object, e As EventArgs) Handles txtBuscaServer.TextChanged

    End Sub

    Private Sub btnDeleteServer_Click(sender As Object, e As EventArgs) Handles btnDeleteServer.Click
        Try
            If dtgServer.Rows.Count > 0 Then
                RadMessageBox.SetThemeName(G_THEME_NAME)
                Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar este servidor?", "Elimar Servidor", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                If ds = System.Windows.Forms.DialogResult.Yes Then
                    dbSQL.transaccionInicia()
                    dbSQL.fncDelete("network", String.Format("srv_id = {0}", dtgServer.CurrentRow.Cells("srv_id").Value), clSQL.opcion.no)
                    dbSQL.fncDelete("account", String.Format("srv_id = {0}", dtgServer.CurrentRow.Cells("srv_id").Value), clSQL.opcion.no)
                    dbSQL.fncDelete("server", String.Format("srv_id = {0}", dtgServer.CurrentRow.Cells("srv_id").Value), clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    CargaServidores(tvCompany.SelectedNode.Value)
                End If
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnAddServer_Click(sender As Object, e As EventArgs) Handles btnAddServer.Click
        AddServer()
    End Sub

    Public Sub AddServer()
        Try

            Dim _frmAddServer As New FrmAddServer
            _frmAddServer.ShowDialog(Me)
            If _frmAddServer.flagCarga Then
                CargaServidores(tvCompany.SelectedNode.Value)
            End If
            _frmAddServer.Dispose()
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub




    Private Sub tvCompany_NodeMouseClick(sender As Object, e As RadTreeViewEventArgs) Handles tvCompany.NodeMouseClick
        If e.Node.Value.ToString.Length > 0 Then
            CargaServidores(e.Node.Value)
            btnDataBaseSearchIp.ToggleState = ToggleState.Off
            dtgServer.Focus()
        End If
    End Sub

    Private Sub btnEditServer_Click(sender As Object, e As EventArgs) Handles btnEditServer.Click
        Try
            If dtgServer.Rows.Count > 0 Then
                Dim _frmAddServer As New FrmAddServer
                _frmAddServer.serverCompany = dtgServer.CurrentRow.Cells("comp_id").Value

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_desc").Value) Then
                    _frmAddServer.serverDesc = dtgServer.CurrentRow.Cells("srv_desc").Value
                Else
                    _frmAddServer.serverDesc = ""
                End If

                If Not IsDBNull(_frmAddServer.serverHostname = dtgServer.CurrentRow.Cells("srv_hostname").Value) Then
                    _frmAddServer.serverHostname = dtgServer.CurrentRow.Cells("srv_hostname").Value
                Else
                    _frmAddServer.serverHostname = ""
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_name").Value) Then
                    _frmAddServer.serverName = dtgServer.CurrentRow.Cells("srv_name").Value
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_virtual").Value) Then
                    _frmAddServer.ServerVirtual = dtgServer.CurrentRow.Cells("srv_virtual").Value
                Else
                    _frmAddServer.ServerVirtual = False
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("osys_name").Value) Then
                    _frmAddServer.serverOS = dtgServer.CurrentRow.Cells("osys_name").Value
                Else
                    _frmAddServer.serverOS = ""
                End If

                _frmAddServer.serverID = dtgServer.CurrentRow.Cells("srv_id").Value
                _frmAddServer.serverStat = dtgServer.CurrentRow.Cells("srv_stat").Value

                If tvCompany.SelectedNode Is Nothing Then
                    _frmAddServer.serverCompanyName = ""
                Else
                    _frmAddServer.serverCompanyName = tvCompany.SelectedNode.Name
                End If

                'Campos para el inventario

                If Not IsDBNull(dtgServer.CurrentRow.Cells("usu_id").Value) Then
                    _frmAddServer.IDUSuario = dtgServer.CurrentRow.Cells("usu_id").Value
                Else
                    _frmAddServer.IDUSuario = 0
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("usu_id").Value) Then
                    _frmAddServer.Usuario = dtgServer.CurrentRow.Cells("usu_name").Value
                Else
                    _frmAddServer.Usuario = 0
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_secure").Value) Then
                    _frmAddServer.Secure = dtgServer.CurrentRow.Cells("srv_secure").Value
                Else
                    _frmAddServer.Secure = False
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_maintenance").Value) Then
                    _frmAddServer.Maintenance = dtgServer.CurrentRow.Cells("srv_maintenance").Value
                Else
                    _frmAddServer.Maintenance = False
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_warranty").Value) Then
                    _frmAddServer.Warranty = dtgServer.CurrentRow.Cells("srv_warranty").Value
                Else
                    _frmAddServer.Warranty = Date.Now
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_provider").Value) Then
                    _frmAddServer.Provider = dtgServer.CurrentRow.Cells("srv_provider").Value
                Else
                    _frmAddServer.Provider = ""
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("inv_valueq").Value) Then
                    _frmAddServer.Valueq = dtgServer.CurrentRow.Cells("inv_valueq").Value
                Else
                    _frmAddServer.Valueq = 0
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("inv_valueusd").Value) Then
                    _frmAddServer.valueusd = dtgServer.CurrentRow.Cells("inv_valueusd").Value
                Else
                    _frmAddServer.valueusd = 0
                End If

                If Not IsDBNull(dtgServer.CurrentRow.Cells("inv_responsable").Value) Then
                    _frmAddServer.responsable = dtgServer.CurrentRow.Cells("inv_responsable").Value
                Else
                    _frmAddServer.responsable = ""
                End If

                'Fin campo para el inventario

                _frmAddServer.ShowDialog(Me)

                If _frmAddServer.flagCarga Then
                    If Not tvCompany.Nodes Is Nothing Then
                        'CargaServidores(tvCompany.SelectedNode.Value)
                        BuscaServer(txtBuscaServer.Text)
                    End If
                End If
                _frmAddServer.Dispose()
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgNetwork_CellClick(sender As Object, e As GridViewCellEventArgs) Handles dtgNetwork.CellClick
        Try
            'If btnDataBaseSearchIp.ToggleState = ToggleState.On Then
            If e.RowIndex >= 0 Then
                CargaServidoresstr(CStr(dtgNetwork.Rows(e.RowIndex).Cells("srv_id").Value))
            End If
            'txtBuscaIp.Text = ""
            'End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgServer_SelectionChanged(sender As Object, e As EventArgs) Handles dtgServer.SelectionChanged
        Try
            If dtgServer.Rows.Count > 0 Then
                btnDataBaseSearchIp.ToggleState = ToggleState.Off
                cargaNetworks(dtgServer.CurrentRow.Cells("srv_id").Value)
                cargaAccount(CInt(dtgServer.CurrentRow.Cells("srv_id").Value))
                execSeleccionaCompany(dtgServer.CurrentRow.Cells("comp_id").Value)
                execCargaWorkGroup(CInt(dtgServer.CurrentRow.Cells("srv_id").Value))
                If Not IsDBNull(dtgServer.CurrentRow.Cells("srv_notes").Value) Then
                    txtNotes.Text = dtgServer.CurrentRow.Cells("srv_notes").Value
                Else
                    txtNotes.Text = ""
                    txtNotes.Tag = ""
                End If
                txtNotes.Tag = dtgServer.CurrentRow.Cells("srv_id").Value

                    TimerPass.Enabled = False
                    progressbarPass.Value1 = 0
                End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgServer_CellDoubleClick(sender As Object, e As GridViewCellEventArgs) Handles dtgServer.CellDoubleClick
        'Al hacer doble clic sobre el servidor cargamos el servidor como temporal
        dtgAccount.Columns("conectartmp").IsCurrent = True
        dtgAccount_CommandCellClick(sender, e)
    End Sub

    Private Sub txtNotes_DoubleClick(sender As Object, e As EventArgs) Handles txtNotes.DoubleClick
        Dim result As Integer = MessageBox.Show("Quiere editar la nota?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            txtNotes.IsReadOnly = False
        End If
    End Sub

    Private Sub txtNotes_LostFocus(sender As Object, e As EventArgs) Handles txtNotes.LostFocus
        Try
            If Not txtNotes.IsReadOnly Then
                txtNotes.IsReadOnly = True
                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("server", "srv_notes= '" & txtNotes.Text & "'", "srv_id = " & txtNotes.Tag, txtNotes.Tag, clSQL.opcion.no)
                dbSQL.transaccionTermina()
                dtgServer.CurrentRow.Cells("srv_notes").Value = txtNotes.Text
            End If
        Catch ex As Exception
            dbSQL.transaccionTermina()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgServer_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles dtgServer.CellFormatting
        Try
            If e.Column.Name = "usu_name" Then
                If IsDBNull(e.Row.Cells("usu_name").Value) Then


                End If
            End If
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub

    Private Sub dtgServer_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles dtgServer.CommandCellClick
        Try
            If e.Column.Name = "usu_name" Then
                dbSQL.transaccionInicia()

                If Not IsDBNull(e.Row.Cells("usu_name").Value) Then
                    Dim ds As DialogResult = RadMessageBox.Show(Me, "<html>Estas seguro que queres colocarte como administrador de este servidor?<br><b>" & e.Row.Cells("usu_name").Value & "</b> ya lo ha reclamado</html>", "Reclamar servidor", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                    If ds = System.Windows.Forms.DialogResult.Yes Then
                        dbSQL.fncUpdate("server", "usu_id = " & G_USER_ID, "srv_id = " & e.Row.Cells(0).Value, e.Row.Cells(0).Value, clSQL.opcion.no)
                    End If
                Else
                    dbSQL.fncUpdate("server", "usu_id = " & G_USER_ID, "srv_id = " & e.Row.Cells(0).Value, e.Row.Cells(0).Value, clSQL.opcion.no)
                End If
                dbSQL.transaccionTermina()
                BuscaServer(txtBuscaServer.Text)
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class


