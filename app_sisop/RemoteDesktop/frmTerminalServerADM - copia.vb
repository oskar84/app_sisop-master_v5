Imports MSTSCLib
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports Telerik.WinControls
Imports Poderosa.TerminalControl
Imports System.Security
Imports System.IO
Imports System.Windows.Forms
Imports System.Drawing


Public Class FrmTerminalServerADM
    Private _DataTable As New DataTable
    Private _ImageList As New ImageList
    Private clickedNode As String


    Declare Function SetWindowPos Lib "user32" (ByVal hwnd As Long, _
       ByVal hWndInsertAfter As Long, ByVal x As Long, ByVal y As Long, _
       ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long) As Long

    Declare Function GetSystemMetrics Lib "user32" (ByVal nIndex As Long) As Long

    Public Const SM_CXSCREEN = 0
    Public Const SM_CYSCREEN = 1
    Public Const HWND_TOP = 0
    Public Const SWP_SHOWWINDOW = &H40

    Public Function AddServer(ByVal _ID As Integer, ByVal _Name As String, ByVal _IP As String, ByVal _Usuario As String, ByVal _Password As String, ByVal _Linux As Boolean) As Boolean
        Try
            Dim _Flag As Boolean = True

            For Each _row As DataRow In _DataTable.Rows
                If _row.Item("srv_name") = _Name Then
                    _Flag = False
                    Exit For
                End If
            Next

            If _Flag Then

                _DataTable.Rows.Add(_ID, _Name, _IP, _Usuario, dbEncrypt.Decrypt(_Password), _Linux)
                execIconos()

            Else

                MuestraActivo(_Name)
                Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_Name)
                If Not IsNothing(_Node) Then
                    _Node(0).Selected = True
                End If

            End If

            Return True
        Catch ex As Exception
            Return False
            dbSQL.Mensaje(ex)
        End Try
    End Function



    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub GeneraDataTable()
        Try
            _DataTable.Columns.Add("srv_id", Type.GetType("System.Int64"))
            _DataTable.Columns.Add("srv_name", Type.GetType("System.String"))
            _DataTable.Columns.Add("net_ip", Type.GetType("System.String"))
            _DataTable.Columns.Add("acc_name", Type.GetType("System.String"))
            _DataTable.Columns.Add("acc_pass", Type.GetType("System.String"))
            _DataTable.Columns.Add("acc_linux", Type.GetType("System.Boolean"))


            tvRemotes.DataSource = _DataTable
            tvRemotes.DisplayMember = "srv_name"
            tvRemotes.ValueMember = "paccd_id"
            tvRemotes.ImageList = _ImageList
            tvRemotes.ImageIndex = 0

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execIconos()
        Try
            For Each _row As DataRow In _DataTable.Rows
                If Not _row.RowState = DataRowState.Deleted Then
                    If SplitPanel2.Controls.Find(_row("srv_name"), True).Length > 0 Then
                        If SplitPanel2.Controls(_row("srv_name")).GetType = GetType(SshTerminalControl) Then
                            Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_row("srv_name"))
                            If _Node.Length > 0 Then
                                _Node(0).Image = My.Resources.console16x16
                            End If
                        Else
                            If DirectCast(SplitPanel2.Controls(_row("srv_name")), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                                Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_row("srv_name"))
                                If _Node.Length > 0 Then
                                    _Node(0).Image = My.Resources.computer_network_green16x16
                                End If
                            End If
                        End If

                    End If
                End If
            Next
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub generaImageList()
        Try

            _ImageList.Images.Add(My.Resources.computer_network_delete216x16)
            _ImageList.Images.Add(My.Resources.computer_network_green16x16)
            _ImageList.Images.Add(My.Resources.computer_network_ok216x16)
            _ImageList.Images.Add(My.Resources.computers_network16x16)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmTerminalServerADM_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        'Antes de cerrar se limpia la memoria
        ClearMemory()
    End Sub

    Private Sub Form1_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        Try
            If G_TIME_ACTIVE Then
                TimerClose.Enabled = True
                TimerClose.Interval = 200
                startTime = DateTime.Now
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub Form1_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Try
            TimerClose.Enabled = False
            MDI.pgbIdle.Value1 = 0
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmTerminalServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
            GeneraDataTable()
            'Version y usuario
            Dim varVersion As String = String.Empty
            varVersion = String.Format("<html><b>Versión:</b> {0} | <b>Usuario:</b> {1} | <b>Nombre:</b> {2} | <b>PC:</b> {3} | <b>IP:</b> {4}</html>", Version_Aplicacion, G_USER_LOGIN, G_USER_NAME, My.Computer.Name, dbSQL.fncGetIp)
            lblVersion.Text = varVersion

            CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
            generaImageList()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub node_MouseDown(ByVal sender As Object, ByVal e As RadTreeViewEventArgs)
        If Control.MouseButtons = MouseButtons.Right Then
            clickedNode = e.Node.Text
        End If
    End Sub

    ''' <summary>
    ''' Evento que se activa cuando un control MSTSC se desconecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub axMsTscAx_OnDisconnected(sender As Object, e As AxMSTSCLib.IMsTscAxEvents_OnDisconnectedEvent)
        'Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Name)
        If _Node.Length > 0 Then
            _Node(0).Image = My.Resources.computer_network_delete216x16
        End If
        ClearMemory()
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando un control MSTSC se conecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub axMsTscAx_OnConnected(sender As Object, e As EventArgs)
        'Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Name)
        If Not IsNothing(_Node) Then
            _Node(0).Image = My.Resources.computer_network_green16x16
            Me.Text = "Terminal Services (" & CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Name & ")"
            ClearMemory()
        End If
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_OnDisconnected(sender As Object, e As ErrorEventArgs)
        Me.Invoke(Sub()
                      Dim control As SshTerminalControl = CType(sender, SshTerminalControl)
                      Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
                      If _Node.Length > 0 Then
                          _Node(0).Image = My.Resources.computer_network_delete216x16
                          If SplitPanel2.Controls.ContainsKey(control.Name) Then
                              DirectCast(SplitPanel2.Controls(control.Name), SshTerminalControl).Dispose()
                              SplitPanel2.Controls.RemoveByKey(control.Name)

                              'se limpia la memoria
                              ClearMemory()
                          End If
                      End If
                  End Sub)
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando un control MSTSC se conecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Terminal_OnConnected(sender As Object, e As EventArgs)
        Me.Invoke(Sub()
                      Dim control As SshTerminalControl = CType(sender, SshTerminalControl)
                      Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
                      If Not IsNothing(_Node) Then
                          _Node(0).Image = My.Resources.console16x16
                          Me.Text = "Console (" & control.Name & ")"
                          ClearMemory()
                      End If
                  End Sub)
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_LoggedOff(sender As Object, e As ErrorEventArgs)
        Me.Invoke(Sub()
                      Dim control As SshTerminalControl = CType(sender, SshTerminalControl)
                      Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
                      If _Node.Length > 0 Then
                          _Node(0).Image = My.Resources.computer_network_delete216x16
                          If SplitPanel2.Controls.ContainsKey(control.Name) Then
                              DirectCast(SplitPanel2.Controls(control.Name), SshTerminalControl).Dispose()
                              SplitPanel2.Controls.RemoveByKey(control.Name)

                              'se limpia la memoria
                              ClearMemory()
                          End If
                      End If
                  End Sub)
    End Sub


    Private Sub NuevaConsola(ByVal _Name As String, ByVal _Ip As String, ByVal _user As String, ByVal _Password As String, Optional ByVal _Port As String = "22")
        Try
            Dim terminalControl As New SshTerminalControl() With { _
             .Font = New Font("Courier New", 10), _
             .ForeColor = Color.LightGray, _
             .BackColor = Color.Black, _
             .HostName = _Ip, _
             .Username = _user.ToLower, _
             .Port = _Port, _
             .Dock = DockStyle.Fill, _
             .TerminalType = TerminalType.VT100, _
             .SshProtocol = SshProtocol.SSH2
         }


            AddHandler terminalControl.Disconnected, AddressOf Terminal_OnDisconnected
            AddHandler terminalControl.Connected, AddressOf Terminal_OnConnected
            AddHandler terminalControl.LoggedOff, AddressOf Terminal_LoggedOff

            SplitPanel2.Controls.Add(terminalControl)
            terminalControl.IdentityFile = ""
            terminalControl.Name = _Name

            terminalControl.Password = New SecureString()

            For Each character As Char In _Password
                terminalControl.Password.AppendChar(character)
            Next

            terminalControl.AsyncConnect()
            terminalControl.BringToFront()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Evento que crear el control y conecta al servidor
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <param name="_IP"></param>
    ''' <param name="_Usuario"></param>
    ''' <param name="_Password"></param>
    ''' <remarks></remarks>
    Public Sub NuevoElemento(ByVal _Name As String, ByVal _IP As String, ByVal _Usuario As String, ByVal _Password As String)
        Try
            Dim _RDPClient As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting
            _RDPClient = New AxMSTSCLib.AxMsRdpClient9NotSafeForScripting()

            SplitPanel2.Controls.Add(_RDPClient)

            AddHandler _RDPClient.OnDisconnected, AddressOf axMsTscAx_OnDisconnected
            AddHandler _RDPClient.OnConnected, AddressOf axMsTscAx_OnConnected

            DirectCast(_RDPClient, System.ComponentModel.ISupportInitialize).BeginInit()
            _RDPClient.Dock = System.Windows.Forms.DockStyle.Fill
            _RDPClient.Enabled = True
            _RDPClient.Name = _Name

            _RDPClient.DesktopWidth = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Width
            _RDPClient.DesktopHeight = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Height

            _RDPClient.Size = New System.Drawing.Size(SplitPanel2.Width, SplitPanel2.Height)
            _RDPClient.Location = New System.Drawing.Point(0, 0)
            _RDPClient.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top

            'Puerto para la conexion de RD
            _RDPClient.AdvancedSettings2.RDPPort = 3389
            _RDPClient.AdvancedSettings2.ContainerHandledFullScreen = 0
            _RDPClient.AdvancedSettings2.SmartSizing = True

            'Parametros para la barra en pantalla completa
            _RDPClient.AdvancedSettings5.ConnectionBarShowMinimizeButton = False
            _RDPClient.AdvancedSettings5.ConnectionBarShowRestoreButton = True

            _RDPClient.AdvancedSettings6.ConnectToAdministerServer = True
            _RDPClient.AdvancedSettings6.ConnectToAdministerServer = True

            _RDPClient.AdvancedSettings7.SmartSizing = True

            'Conecta las unidades a la maquina remota
            _RDPClient.AdvancedSettings8.EnableAutoReconnect = True
            _RDPClient.AdvancedSettings8.RedirectDrives = False
            _RDPClient.AdvancedSettings8.GrabFocusOnConnect = True
            _RDPClient.AdvancedSettings8.DisplayConnectionBar = True
            _RDPClient.AdvancedSettings8.EnableWindowsKey = 1
            _RDPClient.AdvancedSettings8.allowBackgroundInput = 1
            _RDPClient.AdvancedSettings8.AcceleratorPassthrough = 1
            _RDPClient.AdvancedSettings8.BitmapPeristence = 1
            _RDPClient.AdvancedSettings8.Compress = 1
            _RDPClient.AdvancedSettings8.EnableCredSspSupport = True

            _RDPClient.FullScreenTitle = _Name
            'Fin

            _RDPClient.ConnectedStatusText = String.Format("Conectado con {0} ({1})", _Name, _IP)
            _RDPClient.ConnectingText = String.Format("Conectando con {0} ({1})", _Name, _IP)
            _RDPClient.DisconnectedText = String.Format("Desconectado de {0} ({1})", _Name, _IP)

            _RDPClient.TabStop = False

            DirectCast(_RDPClient, System.ComponentModel.ISupportInitialize).EndInit()

            _RDPClient.Server = _IP
            _RDPClient.UserName = _Usuario
            Dim secured As IMsTscNonScriptable = DirectCast(_RDPClient.GetOcx(), IMsTscNonScriptable)
            secured.ClearTextPassword = _Password

            _RDPClient.Connect()
            _RDPClient.BringToFront()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para mostrar el control que se selecciono desde el treeview
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <remarks></remarks>
    Private Sub MuestraActivo(ByVal _Name As String)
        Try
            If SplitPanel2.Controls.Find(_Name, True).Length > 0 Then
                If Not IsDBNull(SplitPanel2.Controls(_Name)) Then
                    SplitPanel2.Controls(_Name).BringToFront()
                    SplitPanel2.Controls(_Name).Focus()
                End If
            Else
                'lblMensaje.Text = String.Format("Desconectado de {0}", _Name)
                'lblMensaje.BringToFront()
            End If
            Me.Text = "Terminal Services (" & _Name & ")"
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cerrar la conexion
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <remarks></remarks>
    Private Sub CierraConexion(ByVal _Name As String)
        Try
            If Not SplitPanel2.Controls(_Name).GetType = GetType(SshTerminalControl) Then
                If DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                    DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Disconnect()
                    SplitPanel2.Controls.RemoveByKey(_Name)
                End If
            Else
                SplitPanel2.Controls.RemoveByKey(_Name)
            End If
            'se limpia la memoria
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Eliminar el servidor
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <remarks></remarks>
    Private Sub EliminaServer(ByVal _Name As String)
        Try

            SplitPanel2.Controls.RemoveByKey(_Name)

            'Eliminamos el nodo
            For Each _rowData As DataRow In _DataTable.Rows
                If Not _rowData.RowState = DataRowState.Deleted Then
                    If _rowData("srv_name") = _Name Then
                        _rowData.Delete()
                        Exit For
                    End If
                End If
            Next

            execIconos()
            'Limpiamos la memoria
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvRemotes_MouseDown(sender As Object, e As MouseEventArgs) Handles tvRemotes.MouseDown
        'Menu para los nodos
        If e.Button = Windows.Forms.MouseButtons.Right Then
            If tvRemotes.SelectedNodes.Count > 0 Then
                If fncIsLinux(tvRemotes.SelectedNode.Name) Then
                    srvConsole.Show(tvRemotes, e.Location)
                Else
                    srvMenu.Show(tvRemotes, e.Location)
                End If
            End If
        End If
    End Sub

    Private Function fncIsLinux(ByVal _Name As String) As Boolean
        Try
            Dim _flagReturn As Boolean = False
            For Each _row As DataRow In _DataTable.Rows
                If _row.Item("srv_name") = _Name Then
                    _flagReturn = _row.Item("acc_linux")
                End If
            Next
            Return _flagReturn
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return False
        End Try
    End Function


    Private Sub tvRemotes_NodeMouseClick(sender As Object, e As Telerik.WinControls.UI.RadTreeViewEventArgs) Handles tvRemotes.NodeMouseClick
        MuestraActivo(e.Node.Name)
    End Sub

    Private Sub tvRemotes_NodeMouseDoubleClick(sender As Object, e As Telerik.WinControls.UI.RadTreeViewEventArgs) Handles tvRemotes.NodeMouseDoubleClick
        Conectar(e.Node.Name)
    End Sub

    ''' <summary>
    ''' Metodo para mostrar el control al momento de seleccionar un nodo
    ''' </summary>
    ''' <param name="_Name">Nombre del control</param>
    ''' <remarks></remarks>
    Private Sub Conectar(ByVal _Name As String)
        Try
            Dim _IP As String = String.Empty
            Dim _login As String = String.Empty
            Dim _Pass As String = String.Empty
            Dim _IDServer As Integer = 0
            Dim _IDNet As Integer = 0
            Dim _IDAcc As Integer = 0
            Dim _FlagExiste As Boolean = False
            Dim _flagLinux As Boolean = False

            For Each _Row As DataRow In _DataTable.Rows
                If Not _Row.RowState = DataRowState.Deleted Then
                    If _Row.Item("srv_name") = _Name Then
                        _IP = _Row.Item("net_ip")
                        _login = _Row.Item("acc_name")
                        _IDServer = _Row.Item("srv_id")
                        _Pass = _Row.Item("acc_pass")
                        _flagLinux = _Row.Item("acc_linux")
                        Exit For
                    End If
                End If
            Next

            For Each _control As Control In SplitPanel2.Controls

                If _control.Name = _Name Then
                    _FlagExiste = True
                    Exit For
                End If

            Next

            If Not _flagLinux Then
                If _FlagExiste Then
                    If DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString >= "1" Then
                        DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).BringToFront()
                    Else
                        DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connect()
                    End If
                Else
                    'execAuditoria(_IDServer, _IDAcc, _IDNet)
                    NuevoElemento(_Name, _IP, _login, _Pass)
                End If
            Else
                If _FlagExiste Then
                    SplitPanel2.Controls(_Name).BringToFront()
                Else
                    NuevaConsola(_Name, _IP, _login, _Pass)
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para ajustar la resolucion de la pantalla
    ''' </summary>
    ''' <param name="_name"></param>
    ''' <remarks></remarks>
    Private Sub AjustarResolucion(ByVal _name As String)
        Try
            If SplitPanel2.Controls.ContainsKey(tvRemotes.SelectedNode.Name) Then
                If Not SplitPanel2.Controls(_name).GetType = GetType(SshTerminalControl) Then
                    DirectCast(SplitPanel2.Controls(_name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Reconnect(CUInt(Size.Width), CUInt(Size.Height))
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo del menu para conectar
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub srvConectar_Click(sender As Object, e As EventArgs) Handles srvConectar.Click
        Conectar(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo del menu para desconectar
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub srvDesconectar_Click(sender As Object, e As EventArgs) Handles srvDesconectar.Click
        CierraConexion(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo del menu para Ajustar pantalla
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub srvAjusPantalla_Click(sender As Object, e As EventArgs) Handles srvAjusPantalla.Click
        AjustarResolucion(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Boton para fullscreen
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnFullScreen_Click(sender As Object, e As EventArgs) Handles btnFullScreen.Click
        execFullScreen()
    End Sub

    ''' <summary>
    ''' Funcion que ejecuta el fullscreen
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub execFullScreen()
        Try
            If SplitPanel2.Controls.ContainsKey(tvRemotes.SelectedNode.Name) Then
                If Not SplitPanel2.Controls(tvRemotes.SelectedNode.Name).GetType = GetType(SshTerminalControl) Then
                    DirectCast(SplitPanel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).FullScreen = True
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Boton para hacer undock
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnUndock_Click(sender As Object, e As EventArgs) Handles btnUndock.Click
        execUndock()
    End Sub

    ''' <summary>
    ''' Metodo para ajustar la resolucion de la pantalla
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnResize_Click(sender As Object, e As EventArgs) Handles btnResize.Click
        AjustarResolucion(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo para hacer undock
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub execUndock()
        Dim _Undock As New FrmTerminalServerUndock
        _Undock.execUndok = DirectCast(SplitPanel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        _Undock.Parent = Me
        _Undock.Show()
        'SplitPanel2.Controls.Add(_Undock.execUndok)
    End Sub

    ''' <summary>
    ''' Metodo para colocar el control en otra ventana
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub srvUndock_Click(sender As Object, e As EventArgs) Handles srvUndock.Click
        execUndock()
    End Sub

    ''' <summary>
    ''' Metodo para colocar el servidor en fullscreen
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub srvFullScreen_Click(sender As Object, e As EventArgs) Handles srvFullScreen.Click
        execFullScreen()
    End Sub

    ''' <summary>
    ''' Metodo para quitar el elemento
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        EliminaServer(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo para conectar la consola al servidor
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub consConectar_Click(sender As Object, e As EventArgs) Handles consConectar.Click
        Conectar(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo para deconectar de la consola
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub consDesconectar_Click(sender As Object, e As EventArgs) Handles consDesconectar.Click
        CierraConexion(tvRemotes.SelectedNode.Name)
    End Sub

    ''' <summary>
    ''' Metodo para remover el elemento 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub consRemove_Click(sender As Object, e As EventArgs) Handles consRemove.Click
        EliminaServer(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub FrmTerminalServerADM_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.FormBorderStyle = Windows.Forms.FormBorderStyle.Sizable
            Me.WindowState = FormWindowState.Maximized
            ' Me.TopMost = False
            RadStatusStrip1.Visible = True
        End If
    End Sub

    Private Sub FrmTerminalServerADM_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick
        SendKeys.Send("{PRTSC}")
        Dim Screenshot As Image = Clipboard.GetImage()
        Screenshot.Save("c:\ScreenShot.jpg", System.Drawing.Imaging.ImageFormat.Jpeg)
    End Sub

    Private Sub btnGroupAdd_Click(sender As Object, e As EventArgs) Handles btnGroupAdd.Click
        Try    
            Dim _Node As New RadTreeNode("Nuevo Grupo1")
            tvRemotes.Nodes.Add(_Node)
        Catch ex As Exception

        End Try
    End Sub
End Class
