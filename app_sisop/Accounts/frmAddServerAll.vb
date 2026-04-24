Imports System.Net
Imports Telerik.WinControls
Imports Telerik.WinControls.Enumerations
Imports Telerik.WinControls.UI

Public Class FrmAddServerAll
    Private _FlagCarga As Boolean = False
    Private _CompanyName As String = String.Empty

    Public Property FlagCarga As Boolean
        Get
            Return _FlagCarga
        End Get
        Set(value As Boolean)

        End Set
    End Property

    Public Property Company As String
        Get
            Return _CompanyName
        End Get
        Set(value As String)

        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub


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
                RadMessageBox.SetThemeName(G_THEME_NAME)
                Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar esta division?", "Elimar Division", MessageBoxButtons.YesNo, RadMessageIcon.Question)
                If ds = System.Windows.Forms.DialogResult.Yes Then
                    Dim varFlag As Boolean = True
                    varFlag = dbSQL.fncRegistroExiste("srv_id", "server", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value))
                    If varFlag Then
                        dbSQL.Mensaje("No se puede borrar, ya que contiene uno o mas servidores.")
                    Else
                        Try
                            tvCompany.SelectedNode.Remove()
                            dbSQL.transaccionInicia()
                            dbSQL.fncDelete("company", String.Format("comp_id = {0}", tvCompany.SelectedNode.Value), clSQL.opcion.no)
                            dbSQL.transaccionTermina()
                        Catch ex As Exception
                            dbSQL.transaccionCancela()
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


    Private Sub FrmAddServerAll_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmAddServerAll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        execCargaGrupos()
        CargaSistemas()
        CargaCompanias()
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

    Public Sub execCargaGrupos()
        Try

            Dim varSQL As String = String.Empty
            Dim _DatatableGroup As New DataTable

            varSQL = "SELECT * FROM workgroup ORDER BY wgr_name ASC"

            _DatatableGroup = dbSQL.fncSelect(varSQL)

            txtGrupo.AutoCompleteDataSource = _DatatableGroup
            txtGrupo.AutoCompleteDisplayMember = "wgr_name"
            txtGrupo.AutoCompleteValueMember = "wgr_id"


        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        'MsgBox(cmbSistemop.SelectedValue)
        execGraba()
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

    Private Sub execGraba()
        Try
            If validaControles() Then
                Dim varIntIndentity As Integer = 0

                'Grabamos Servidor
                Dim varSQLCampo As String = String.Empty
                Dim varSQLvalores As String = String.Empty
                varSQLCampo = "srv_name, srv_hostname, "

                varSQLvalores = String.Format("'{0}', ", txtName.Text.ToUpper)
                varSQLvalores &= String.Format("'{0}', ", txtHostname.Text.ToUpper)

                If txtDesc.Text.Length > 0 Then
                    varSQLCampo &= "srv_desc, "
                    varSQLvalores &= String.Format("'{0}', ", txtDesc.Text.ToUpper)
                End If

                varSQLCampo &= "osys_id, "
                varSQLvalores &= String.Format("{0}, ", cmbSistemop.SelectedValue)

                varSQLCampo &= "srv_virtual, "

                If rbtnVirtual.IsChecked Then
                    varSQLvalores &= String.Format("{0}, ", 1)
                Else
                    varSQLvalores &= String.Format("{0}, ", 0)
                End If

                varSQLCampo &= "srv_date, srv_stat, comp_id"

                varSQLvalores &= String.Format("GETDATE(), ")

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQLvalores &= String.Format("1, ")
                Else
                    varSQLvalores &= String.Format("0, ")
                End If

                _CompanyName = tvCompany.SelectedNode.Name
                varSQLvalores &= String.Format("{0} ", tvCompany.SelectedNode.Value)

                dbSQL.transaccionInicia()
                dbSQL.fncInsert("server", varSQLCampo, varSQLvalores, clSQL.opcion.no)
                varIntIndentity = dbSQL.fncRetornaScopIdentity

                'Graba los WorkGroups
                If txtGrupo.Text.Length > 0 Then
                    For Each value As RadTokenizedTextItem In txtGrupo.Items
                        dbSQL.fncSqlInsertDetalle("workgroup_server", "srv_id, wgr_id", varIntIndentity & ", " & value.Value)
                    Next
                End If
                dbSQL.fncInsertDetalle(clSQL.opcion.no)

                'Graba Usuario
                varSQLvalores = String.Empty
                varSQLCampo = String.Empty
                varSQLCampo = "acc_name, acc_pass, "
                varSQLvalores = String.Format("'{0}', ", txtUsuario.Text.ToUpper)
                varSQLvalores &= String.Format("'{0}', ", dbEncrypt.Encrypt(txtPassword.Text))

                If txtDominio.Text.Length > 0 Then
                    varSQLCampo &= "acc_domain, "
                    varSQLvalores &= String.Format("'{0}', ", txtDominio.Text.ToUpper)
                End If

                varSQLCampo &= "acc_stat, srv_id"

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQLvalores &= String.Format("1, ")
                Else
                    varSQLvalores &= String.Format("0, ")
                End If

                varSQLvalores &= String.Format("{0} ", varIntIndentity)


                dbSQL.fncInsert("account", varSQLCampo, varSQLvalores, clSQL.opcion.no)

                'Graba Network
                varSQLvalores = String.Empty
                varSQLCampo = String.Empty

                varSQLCampo = "net_ip,"

                If txtNAT.Text.Replace(" ", "").Length > 3 Then
                    varSQLCampo &= " net_nat, "
                End If

                varSQLCampo &= " net_stat, srv_id"

                varSQLvalores = String.Format("'{0}', ", txtIP.Text.Replace(" ", ""))

                If txtNAT.Text.Replace(" ", "").Length > 3 Then
                    varSQLvalores &= String.Format("'{0}', ", txtNAT.Text.Replace(" ", ""))
                End If

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQLvalores &= String.Format("1, ")
                Else
                    varSQLvalores &= String.Format("0, ")
                End If

                varSQLvalores &= String.Format("{0} ", varIntIndentity)

                dbSQL.fncInsert("network", varSQLCampo, varSQLvalores, clSQL.opcion.no)

                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function validaControles() As Boolean
        Try
            Dim _Flag As Boolean = True
            Dim varStrMensaje As String = "Este Campo es necesario"

            If txtName.Text.Length > 0 Then
                ErrorPro.SetError(txtName, "")
            Else
                ErrorPro.SetError(txtName, varStrMensaje)
                _Flag = False
            End If

            If Not tvCompany.SelectedNode Is Nothing Then
                ErrorPro.SetError(tvCompany, "")
            Else
                ErrorPro.SetError(tvCompany, "Debe seleccionar una empresa")
                _Flag = False
            End If

            If txtHostname.Text.Length > 0 Then

                If Not dbSQL.fncRegistroExiste("srv_hostname", "server", String.Format("srv_hostname = '{0}'", txtHostname.Text)) Then
                    ErrorPro.SetError(txtHostname, "")
                Else
                    ErrorPro.SetError(txtHostname, "Este HOSTNAME ya se encuentran en la base de datos")
                    _Flag = False
                End If
            Else
                ErrorPro.SetError(txtHostname, varStrMensaje)
                _Flag = False
            End If

            If txtUsuario.Text.Length > 0 Then
                ErrorPro.SetError(txtUsuario, "")
            Else
                ErrorPro.SetError(txtUsuario, varStrMensaje)
                _Flag = False
            End If

            If cmbSistemop.SelectedIndex >= 0 Then
                ErrorPro.SetError(cmbSistemop, "")
            Else
                ErrorPro.SetError(cmbSistemop, varStrMensaje)
                _Flag = False
            End If

            If txtPassword.Text.Length > 0 Then
                ErrorPro.SetError(txtPassword, "")
            Else
                ErrorPro.SetError(txtPassword, varStrMensaje)
                _Flag = False
            End If

            If txtDesc.Text.Length > 0 Then
                ErrorPro.SetError(txtDesc, "")
            Else
                ErrorPro.SetError(txtDesc, varStrMensaje)
                _Flag = False
            End If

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

            If txtIP.Text.Length > 0 Then
                If IsAddressValid(txtIP.Text) Then
                    If Not dbSQL.fncRegistroExiste("net_ip", "network", String.Format("net_ip = '{0}' or net_nat = '{0}'", txtIP.Text)) Then
                        ErrorPro.SetError(txtIP, "")
                    Else
                        ErrorPro.SetError(txtIP, "Esta IP ya se encuentra en uso")
                        _Flag = False
                    End If
                Else
                    ErrorPro.SetError(txtIP, "Ingrese una IP Valida")
                    _Flag = False
                End If
            Else
                ErrorPro.SetError(txtIP, varStrMensaje)
                _Flag = False
            End If

            If txtNAT.Text.Length > 0 Then
                If IsAddressValid(txtNAT.Text) Then
                    If Not dbSQL.fncRegistroExiste("net_nat", "network", String.Format("net_ip = '{0}' or net_nat = '{0}'", txtIP.Text)) Then
                        ErrorPro.SetError(txtNAT, "")
                    Else
                        ErrorPro.SetError(txtNAT, "Esta NAT ya se encuentra en uso")
                        _Flag = False
                    End If
                Else
                    ErrorPro.SetError(txtNAT, "Ingrese una IP Valida")
                    _Flag = False
                End If
                End If

            Return _Flag
        Catch ex As Exception
            Return False
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Public Function IsAddressValid(ByVal addrString As String) As Boolean

        Dim address As IPAddress = Nothing
        Return IPAddress.TryParse(addrString, address)

    End Function


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

End Class
