Imports Telerik.WinControls.UI
Imports Telerik.WinControls

Public Class FrmAddServerProv
    Private _idAccess As Integer = 0
    Private _DataTableServerdb As New DataTable
    Private _DataTableAccountdb As New DataTable
    Private _DataTableNetworkdb As New DataTable

    Private _IP As String = String.Empty
    Private _NAT As String = String.Empty
    Private _Server As String = String.Empty
    Private _LoadInfo As Boolean = False
    Private _ID As Integer = 0

    Public Property LoadInfo As Boolean
        Get
            Return False
        End Get
        Set(value As Boolean)
            _LoadInfo = value
        End Set
    End Property

    Public Property ID As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)

        End Set
    End Property

    Public Property IP As String
        Get
            Return _IP
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property NAT As String
        Get
            Return _NAT
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property Server As String
        Get
            Return _Server
        End Get
        Set(value As String)

        End Set
    End Property

    Public Property IdAccess As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _idAccess = value
        End Set
    End Property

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


            _ServerID = dtgServer.CurrentRow.Cells("srv_id").Value
            _ServerName = dtgServer.CurrentRow.Cells("srv_name").Value
            _ServerHostname = dtgServer.CurrentRow.Cells("srv_hostname").Value
            _ServerDesc = dtgServer.CurrentRow.Cells("srv_desc").Value
            _AccountID = dtgAccount.CurrentRow.Cells("acc_id").Value
            _AccountName = dtgAccount.CurrentRow.Cells("acc_name").Value

            If IsDBNull(dtgAccount.CurrentRow.Cells("acc_domain").Value) Then
                _AccountDomain = ""
            Else
                _AccountDomain = dtgAccount.CurrentRow.Cells("acc_domain").Value
            End If

            _NetworkID = dtgNetwork.CurrentRow.Cells("net_id").Value
            _NetworkIP = dtgNetwork.CurrentRow.Cells("net_ip").Value

            If IsDBNull(dtgNetwork.CurrentRow.Cells("net_nat").Value) Then
                _NetworkNat = ""
            Else
                _NetworkNat = dtgNetwork.CurrentRow.Cells("net_nat").Value
            End If
            If Not _LoadInfo Then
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
            Else
                Dim theParentForm1 As FrmCertAdd = TryCast(Me.Owner, FrmCertAdd)
                theParentForm1.AddServer(_ServerID, _ServerName, _NetworkIP, _NetworkNat)

                '_IP = _NetworkIP
                '_NAT = _NetworkNat
                '_Server = _ServerName
                '_ID = _ServerID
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
            _FlagExiste = dbSQL.fncRegistroExiste("pacc_id", "provider_access_det", String.Format("pacc_id = {0} and srv_id = {1}", _idAccess, _IDserver))

            'Si no existe lo agregamos
            If Not _FlagExiste Then
                '_DataTableServer.Rows.Add(_IDserver, _NameServer, _Hostaname, _Desc, _
                '                          _IDAccount, _NameUser, _DomainUser, _
                '                          _IdNetworl, _IP, _Nat)

                Dim varSQLCampos As String = String.Empty
                Dim varSQLValores As String = String.Empty

                varSQLCampos &= "paccd_stat, "
                varSQLCampos &= "paccd_date, "
                varSQLCampos &= "srv_id, "
                varSQLCampos &= "acc_id, "
                varSQLCampos &= "net_id, "
                varSQLCampos &= "pacc_id "

                varSQLValores &= String.Format("1, ")
                varSQLValores &= String.Format("GETDATE(), ")
                varSQLValores &= String.Format("'{0}', ", _IDserver)
                varSQLValores &= String.Format("'{0}', ", _IDAccount)
                varSQLValores &= String.Format("'{0}', ", _IdNetworl)
                varSQLValores &= String.Format("'{0}' ", _idAccess)

                dbSQL.transaccionInicia()
                dbSQL.fncInsert("provider_access_det", varSQLCampos, varSQLValores, clSQL.opcion.no)
                dbSQL.fncExecuteSql("exec sp_access_notify_Alter " & _idAccess & ", '" & G_USER_NAME & "'")
                dbSQL.transaccionTermina()

                lblMensaje.Text = "Servidor " & _NameServer & " agregado"
                lblMensaje.Visibility = ElementVisibility.Visible
                Timer1.Stop()
                Timer1.Start()

                'Me.Close()
            Else
                dbSQL.Mensaje("Este servidor ya se encuentra agregado")
            End If

        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub txtBuscaServer_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscaServer.KeyDown
        If e.KeyCode = Keys.Enter Then
            CargaServidor(txtBuscaServer.Text)
        End If
    End Sub

    ''' <summary>
    ''' Metodo para cargar los Servidores de la base de datos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargaServidor(ByVal _Name As String)
        Try
            If _Name.Length > 0 Then

                Dim varSQL As String = String.Empty
                varSQL = String.Format("SELECT srv_id, srv_name, srv_hostname, srv_desc FROM server WHERE srv_name LIKE '%{0}%' OR srv_hostname LIKE '%{0}%' AND srv_stat = 1 ORDER BY srv_hostname ASC", _Name)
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
                varSQL = String.Format("SELECT acc_id, acc_name, acc_domain, acc_pass, srv_id FROM account WHERE srv_id = {0} AND acc_stat = 1", _IDServer)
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
    Private Sub CargaNetworks(ByVal _IDServer As Integer, Optional _IP As String = "")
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

    Private Sub FrmAddServerProv_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub FrmAddServerProv_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub dtgNetwork_CellClick(sender As Object, e As GridViewCellEventArgs) Handles dtgNetwork.CellClick

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblMensaje.Text = ""
        lblMensaje.Visibility = ElementVisibility.Hidden
        Timer1.Enabled = False
    End Sub
End Class
