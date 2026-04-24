Imports MSTSCLib
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports Telerik.WinControls
Imports System.Security
Imports System.IO
Imports Rebex.TerminalEmulation
Imports Rebex.Net

Public Class FrmTerminalServer
    Private _DataTable As New DataTable
    Private _ImageList As New ImageList
    Private clickedNode As String
    Private _TimeRemain As TimeSpan
    'Private _Ssh As New List(Of Ssh)
    Private lblMessage As New Label

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub CargaDatos()
        Try
            Dim varSQL As String = String.Empty

            varSQL &= "SELECT "
            varSQL &= "		A.paccd_id, "
            varSQL &= "		B.pacc_id, "
            varSQL &= "		A.paccd_stat, "
            varSQL &= "		A.paccd_date, "
            varSQL &= "		A.srv_id, "
            varSQL &= "		C.srv_name, "
            varSQL &= "		C.srv_hostname, "
            varSQL &= "		A.acc_id, "
            varSQL &= "		D.acc_name, "
            varSQL &= "		D.acc_domain, "
            varSQL &= "		D.acc_pass, "
            varSQL &= "		A.net_id, "
            varSQL &= "		E.net_ip, "
            varSQL &= "		E.net_nat,  "
            varSQL &= "		A.pacc_id, "
            varSQL &= "		B.pacc_date_start, "
            varSQL &= "		B.pacc_stat, "
            varSQL &= "		B.pacc_date_end, "
            varSQL &= "		F.osys_rdesktop  "
            varSQL &= "FROM "
            varSQL &= "		provider_access_det A "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		provider_access B "
            varSQL &= "	ON "
            varSQL &= "		A.pacc_id = B.pacc_id "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		server C "
            varSQL &= "	ON "
            varSQL &= "		A.srv_id = C.srv_id "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		account D "
            varSQL &= "	ON "
            varSQL &= "		A.acc_id = D.acc_id"
            varSQL &= "	LEFT OUTER JOIN"
            varSQL &= "		network E"
            varSQL &= "	ON"
            varSQL &= "		A.net_id = E.net_id "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		operative_system F "
            varSQL &= "	ON "
            varSQL &= "		F.osys_id = C.osys_id "
            varSQL &= "WHERE "
            varSQL &= String.Format("		A.paccd_stat = 1 ")
            varSQL &= String.Format("		AND B.usu_id = {0} ", G_USER_ID)
            varSQL &= String.Format("		AND GETDATE() BETWEEN B.pacc_date_start AND B.pacc_date_end ")
            varSQL &= String.Format("		AND B.pacc_stat = 1 ")

            _DataTable = dbSQL.fncSelect(varSQL)

            If _DataTable.Rows.Count > 0 Then
                G_SESSION_ID = _DataTable.Rows(0).Item("pacc_id")
                'Me.Text = Me.Text & "(" & G_SESSION_ID & ")"
                lblTime.Text = _DataTable.Rows(0).Item("pacc_date_end")

                _TimeRemain = Now().Subtract(lblTime.Text)

                'MsgBox((Math.Abs(CInt(Math.Floor(_TimeRemain.Hours)) Mod 60)))

                If Math.Abs(CInt(Math.Floor(_TimeRemain.Hours)) Mod 60) = 0 And _
                  Math.Abs(CInt(Math.Floor(_TimeRemain.TotalMinutes)) Mod 60) <= 10 Then

                    lblTime.ForeColor = Color.Red

                ElseIf _
                        Math.Abs(CInt(Math.Floor(_TimeRemain.Hours)) Mod 60) = 0 And _
                        Math.Abs(CInt(Math.Floor(_TimeRemain.TotalMinutes)) Mod 60) >= 11 And _
                        Math.Abs(CInt(Math.Floor(_TimeRemain.TotalMinutes)) Mod 60) <= 20 Then

                    lblTime.ForeColor = Color.Orange

                Else

                    lblTime.ForeColor = Color.DarkGreen

                End If

            Else
                G_SESSION_ID = 0
                lblTime.Text = ""
                Me.Text = "Terminal Services"
            End If

            tvRemotes.DataSource = _DataTable
            tvRemotes.DisplayMember = "srv_name"
            tvRemotes.ValueMember = "paccd_id"
            tvRemotes.ImageList = _ImageList
            tvRemotes.ImageIndex = 0
            execValidaControles()
            execIconos()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    ''' <summary>
    ''' Funcion para validar si existe el nodo, de lo contrario elimina el control
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub execValidaControles()
        Try
            Dim _ListControl As New List(Of Control)

            For Each _Control As Control In SplitPanel2.Controls
                'Buscamos el nodo
                Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_Control.Name)
                If Not _Node.Length > 0 Then
                    'Si el nodo no existe borramos el control
                    'SplitPanel2.Controls.RemoveByKey(_Control.Name)
                    _ListControl.Add(_Control)
                End If
            Next

            For Each _Item As Control In _ListControl
                SplitPanel2.Controls.RemoveByKey(_Item.Name)
            Next
            'se limpia la memoria
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execIconos()
        Try
            For Each _row As DataRow In _DataTable.Rows
                'If Not _row.RowState = DataRowState.Deleted Then
                '    If SplitPanel2.Controls.Find(_row("srv_name"), True).Length > 0 Then
                '        If SplitPanel2.Controls(_row("srv_name")).GetType = GetType(TerminalControl) Then
                '            Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_row("srv_name"))
                '            If _Node.Length > 0 Then
                '                _Node(0).Image = My.Resources.console16x16
                '            End If
                '        Else
                '            If DirectCast(SplitPanel2.Controls(_row("srv_name")), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                '                Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_row("srv_name"))
                '                If _Node.Length > 0 Then
                '                    _Node(0).Image = My.Resources.computer_network_green16x16
                '                End If
                '            End If
                '        End If

                '    End If
                'End If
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
            _ImageList.Images.Add(My.Resources.console16x16)
            _ImageList.Images.Add(My.Resources.console_accept16x16)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmTerminalServer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        'frmkeylogger.Close()
        Application.Exit()
    End Sub

    Private Sub FrmTerminalServer_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        'If (e.KeyCode = Keys.K AndAlso e.Modifiers = Keys.Control) Then
        '    frmkeylogger.Show()
        'End If
    End Sub

    Private Sub FrmTerminalServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()

            'Este label es que se muestra si no existe el control de escritorio remoto
            'Rebex.Licensing.Key = "==ArLzaKqQztcslVHgjnNWX1SbA3Xh88CDd6qrTSHb/rkE=="
            SplitPanel2.Controls.Add(lblMessage)

            lblMessage.Width = SplitPanel2.Width
            lblMessage.Height = SplitPanel2.Height
            lblMessage.Location = New Point(0, 0)
            lblMessage.Text = ""
            lblMessage.TextAlign = ContentAlignment.MiddleCenter
            lblMessage.Anchor = AnchorStyles.Bottom And AnchorStyles.Left And AnchorStyles.Right And AnchorStyles.Top

            'Version y usuario
            Dim varVersion As String = String.Empty
            varVersion = String.Format("<html><b>Versión:</b> {0} | <b>Usuario:</b> {1} | <b>Nombre:</b> {2} | <b>PC:</b> {3} | <b>IP:</b> {4}</html>", Version_Aplicacion, G_USER_LOGIN, G_USER_NAME, My.Computer.Name, dbSQL.fncGetIp)
            lblVersion.Text = varVersion

            CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
            generaImageList()
            'generaDataTable()
            CargaDatos()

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
        Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
        If _Node.Length > 0 Then
            _Node(0).Image = My.Resources.computer_network_delete216x16
        End If
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando un control MSTSC se conecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub axMsTscAx_OnConnected(sender As Object, e As EventArgs)
        Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
        If Not IsNothing(_Node) Then
            _Node(0).Image = My.Resources.computer_network_green16x16
            Me.Text = "Terminal Services (" & control.Name & ") Session ID (" & G_SESSION_ID & ")"
        End If
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_OnDisconnected(sender As Object, e As EventArgs)
        Dim _name As String = CType(sender, Control).Name

        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_name)
        If Not IsNothing(_Node) Then
            _Node(0).Image = My.Resources.computer_network_delete216x16
            Me.Text = "Terminal Services (" & _name & ") Session ID (" & G_SESSION_ID & ")"
            SplitPanel2.Controls.RemoveByKey(_name)
        End If
        ClearMemory()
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
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_OnDisconnected(sender As Object, e As System.IO.ErrorEventArgs)

        Dim _name As String = CType(sender, Control).Name

        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_name)

        If _Node.Length > 0 Then
            _Node(0).Image = My.Resources.computer_network_delete216x16
            SplitPanel2.Controls.RemoveByKey(_name)
        End If
        ClearMemory()


    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando un control MSTSC se conecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Terminal_OnConnected(sender As Object, e As EventArgs)
        Me.Invoke(Sub()
                      'Dim control As TerminalControl = CType(sender, SshTerminalControl)
                      'Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
                      'If Not IsNothing(_Node) Then
                      '    _Node(0).Image = My.Resources.console16x16
                      '    Me.Text = "Console (" & control.Name & ") Session ID (" & G_SESSION_ID & ")"
                      'End If
                  End Sub)
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_LoggedOff(sender As Object, e As System.IO.ErrorEventArgs)
        Me.Invoke(Sub()
                      'Dim control As SshTerminalControl = CType(sender, SshTerminalControl)
                      'Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
                      'If _Node.Length > 0 Then
                      '    _Node(0).Image = My.Resources.computer_network_delete216x16
                      '    If SplitPanel2.Controls.ContainsKey(control.Name) Then
                      '        DirectCast(SplitPanel2.Controls(control.Name), SshTerminalControl).Dispose()
                      '        SplitPanel2.Controls.RemoveByKey(control.Name)

                      '        'se limpia la memoria
                      '        ClearMemory()
                      '    End If
                      'End If
                  End Sub)
    End Sub


    Private Sub NuevaConsola(ByVal _Name As String, ByVal _Ip As String, ByVal _user As String, ByVal _Password As String, Optional ByVal _Port As String = "22")
        Try
            'Dim _Terminal As New TerminalControl
            '' create a new Ssh object
            'Dim ssh As Ssh = New Ssh()

            '' connect to the SSH server
            'ssh.Connect(_Ip)

            '' login to the SSH server
            'ssh.Login(_user, _Password)


            'Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_Name)
            'If Not IsNothing(_Node) Then
            '    _Node(0).Image = My.Resources.console16x16
            '    Me.Text = "Terminal Services (" & _Name & ") Session ID (" & G_SESSION_ID & ")"
            'End If


            'AddHandler _Terminal.Disconnected, AddressOf Terminal_OnDisconnected
            '_Terminal.Height = SplitPanel2.Height
            '_Terminal.Width = SplitPanel2.Width
            '_Terminal.Dock = DockStyle.Fill
            '_Terminal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
            'SplitPanel2.Controls.Add(_Terminal)
            '_Terminal.Name = _Name

            '' bind the connected and authenticated Ssh instance to the terminal control
            ''_Terminal.Bind(ssh)



            '_Ssh.Add(ssh)

            '_Terminal.Tag = ssh.LocalEndPoint.ToString
            '_Terminal.BringToFront()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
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
                lblMessage.Text = String.Format("Desconectado de {0}", _Name)
                lblMessage.BringToFront()
            End If
            Me.Text = "Terminal Services (" & _Name & ") Session ID (" & G_SESSION_ID & ")"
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
            'If Not SplitPanel2.Controls(_Name).GetType = GetType(TerminalControl) Then
            '    If DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
            '        DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Disconnect()
            '    End If
            '    SplitPanel2.Controls.RemoveByKey(_Name)
            'Else

            '    For x As Integer = 0 To _Ssh.Count - 1
            '        If _Ssh(x).LocalEndPoint.ToString = DirectCast(SplitPanel2.Controls(_Name), TerminalControl).Tag Then
            '            _Ssh(x).Disconnect()
            '            _Ssh.RemoveAt(x)
            '            DirectCast(SplitPanel2.Controls(_Name), TerminalControl).Unbind()
            '            Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_Name)
            '            If Not IsNothing(_Node) Then
            '                _Node(0).Image = My.Resources.computer_network_delete216x16
            '            End If
            '            SplitPanel2.Controls.RemoveByKey(_Name)
            '            Exit For
            '        End If
            '    Next
            'End If
            'Limpiamos la memoria
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvRemotes_MouseDown(sender As Object, e As MouseEventArgs) Handles tvRemotes.MouseDown
        'Menu para los nodos
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            If tvRemotes.SelectedNodes.Count > 0 Then
                If Not fncIsLinux(tvRemotes.SelectedNode.Name) Then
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
                    _flagReturn = _row.Item("osys_rdesktop")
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
            Dim _flagWindows As Boolean = False

            For Each _Row As DataRow In _DataTable.Rows
                If Not _Row.RowState = DataRowState.Deleted Then
                    If _Row.Item("srv_name") = _Name Then

                        _IDServer = _Row.Item("srv_id")
                        _Pass = _Row.Item("acc_pass")
                        _flagWindows = _Row.Item("osys_rdesktop")

                        If IsDBNull(_Row.Item("net_nat")) Then
                            _IP = _Row.Item("net_ip")
                        Else
                            _IP = _Row.Item("net_nat")
                        End If

                        If IsDBNull(_Row.Item("acc_domain")) Then
                            _login = _Row.Item("acc_name")
                        Else
                            If _flagWindows Then
                                _login = _Row.Item("acc_domain") & "\" & _Row.Item("acc_name")
                            Else
                                _login = _Row.Item("acc_name").ToString.ToLower
                            End If
                        End If

                        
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

            If _flagWindows Then
                If _FlagExiste Then
                    If DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString = "1" Then
                        DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).BringToFront()
                    Else
                        DirectCast(SplitPanel2.Controls(_Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connect()
                    End If
                Else
                    execAuditoria(_IDServer, _IDAcc, _IDNet)
                    NuevoElemento(_Name, _IP, _login, dbEncrypt.Decrypt(_Pass))
                End If
            Else
                If _FlagExiste Then
                    SplitPanel2.Controls(_Name).BringToFront()
                Else
                    NuevaConsola(_Name, _IP, _login, dbEncrypt.Decrypt(_Pass))
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execAuditoria(ByVal _IDServer As Integer, ByVal _IDAcc As Integer, ByVal _IDNet As Integer)
        Try
            Dim varSqlCampos As String = String.Empty
            Dim varSqlValores As String = String.Empty

            varSqlCampos &= " usu_id, "
            varSqlCampos &= " srv_id, "
            varSqlCampos &= " acc_id, "
            varSqlCampos &= " net_id, "
            varSqlCampos &= " paud_ip, "
            varSqlCampos &= " paud_hostname, "
            varSqlCampos &= " paud_date "

            varSqlValores &= String.Format("{0}, ", G_USER_ID)
            varSqlValores &= String.Format("{0}, ", _IDServer)
            varSqlValores &= String.Format("{0}, ", _IDAcc)
            varSqlValores &= String.Format("{0}, ", _IDNet)

            varSqlValores &= String.Format("CONVERT(char(15), CONNECTIONPROPERTY('client_net_address')), ")
            varSqlValores &= String.Format("HOST_NAME(), ")
            varSqlValores &= String.Format("GETDATE() ")

            dbSQL.transaccionInicia()
            dbSQL.fncInsert("provider_audit", varSqlCampos, varSqlValores, clSQL.opcion.no)
            dbSQL.transaccionTermina()

        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para ajustar la resolucion de la pantalla
    ''' </summary>
    ''' <param name="_name"></param>
    ''' <remarks></remarks>
    Private Sub AjustarResolucion(ByVal _name As String)
        'Try
        '    If SplitPanel2.Controls.ContainsKey(tvRemotes.SelectedNode.Name) Then
        '        If Not SplitPanel2.Controls(_name).GetType = GetType(SshTerminalControl) Then
        '            DirectCast(SplitPanel2.Controls(_name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Reconnect(CUInt(Size.Width), CUInt(Size.Height))
        '        End If
        '    End If
        'Catch ex As Exception
        '    dbSQL.Mensaje(ex)
        'End Try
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

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        CargaDatos()
    End Sub


    ''' <summary>
    ''' Timer para el control de los accesos por tiempo
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            'Recorremos el DataTable
            'For Each _row As DataRow In _DataTable.Rows

            '    If Not _row.RowState = DataRowState.Deleted Then
            '        'Validamos el status del documento
            '        If CBool(_row("pacc_stat")) Then
            '            'Validamos el status del detalle
            '            If CBool(_row("paccd_stat")) Then
            '                'Comparamos las horas
            '                If _row("pacc_date_end") <= DateTime.Now Then
            '                    'Elimina El control
            '                    EliminaControlAxMSTSC(_row("srv_name"))

            '                    'Eliminamos el nodo
            '                    EliminaNodo(_row("srv_name"))
            '                End If
            '            Else
            '                'Elimina El control
            '                EliminaControlAxMSTSC(_row("srv_name"))

            '                'Eliminamos el nodo
            '                EliminaNodo(_row("srv_name"))
            '            End If
            '        Else
            '            'Elimina El control
            '            EliminaControlAxMSTSC(_row("srv_name"))

            '            'Eliminamos el nodo
            '            EliminaNodo(_row("srv_name"))
            '        End If
            '    End If
            'Next

            'Try
            '    dbSQL.transaccionInicia()
            '    dbSQL.fncUpdateDetalle(clSQL.opcion.no)
            '    dbSQL.transaccionTermina()
            'Catch ex As Exception
            '    dbSQL.transaccionCancela()
            'End Try

            CargaDatos()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para buscar y eliminar el nodo
    ''' </summary>
    ''' <param name="_name"></param>
    ''' <remarks></remarks>
    Private Sub EliminaNodo(ByVal _name As String)
        Try
            For Each _rowData As DataRow In _DataTable.Rows
                If Not _rowData.RowState = DataRowState.Deleted Then
                    If _rowData("srv_name") = _name Then
                        dbSQL.fncSqlUpdateDetalle("provider_access_det", "paccd_stat = 0", _
                                                  String.Format("paccd_id = {0}", _rowData("paccd_id")), _rowData("paccd_id"))
                        _rowData.Delete()
                        Exit For
                    End If
                End If
            Next
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Eliminamos el control
    ''' </summary>
    ''' <param name="_name"></param>
    ''' <remarks></remarks>
    Private Sub EliminaControlAxMSTSC(ByVal _name As String)
        Try
            If SplitPanel2.Controls.ContainsKey(_name) Then
                'Eliminamos el control
                SplitPanel2.Controls.RemoveByKey(_name)
                'limpiamos memoria
                ClearMemory()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnFullScreen_Click(sender As Object, e As EventArgs) Handles btnFullScreen.Click
        execFullScreen()
    End Sub

    Private Sub execFullScreen()
        'Try
        '    If SplitPanel2.Controls.ContainsKey(tvRemotes.SelectedNode.Name) Then
        '        If Not SplitPanel2.Controls(tvRemotes.SelectedNode.Name).GetType = GetType(SshTerminalControl) Then
        '            DirectCast(SplitPanel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).FullScreen = True
        '        End If
        '    End If
        'Catch ex As Exception
        '    dbSQL.Mensaje(ex)
        'End Try
    End Sub

    Private Sub btnUndock_Click(sender As Object, e As EventArgs) Handles btnUndock.Click
        execUndock()
    End Sub

    Private Sub btnResize_Click(sender As Object, e As EventArgs) Handles btnResize.Click
        AjustarResolucion(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub execUndock()
        Dim _Undock As New FrmTerminalServerUndock
        '_Undock.execUndok = DirectCast(SplitPanel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        _Undock.Show()
    End Sub

    Private Sub srvUndock_Click(sender As Object, e As EventArgs) Handles srvUndock.Click
        execUndock()
    End Sub

    Private Sub srvFullScreen_Click(sender As Object, e As EventArgs) Handles srvFullScreen.Click
        execFullScreen()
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

    Private Sub tvRemotes_NodeCheckedChanged(sender As Object, e As TreeNodeCheckedEventArgs) Handles tvRemotes.NodeCheckedChanged
        MsgBox("Test")
    End Sub
End Class
