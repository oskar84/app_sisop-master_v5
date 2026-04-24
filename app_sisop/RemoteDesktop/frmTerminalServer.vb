Imports MSTSCLib
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports Telerik.WinControls
Imports System.Security
Imports System.IO
Imports System.Threading.Tasks
Imports Renci.SshNet

Public Class FrmTerminalServer
    Private _DataTable As New DataTable
    Private _ImageList As New ImageList
    Private clickedNode As String
    Private _TimeRemain As TimeSpan
    Private _SshClients As New Dictionary(Of String, SshClient)
    Private lblMessage As New Label

    Public Sub New()
        InitializeComponent()
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub CargaDatos()
        Try
            Dim varSQL As String = String.Empty
            varSQL &= "SELECT "
            varSQL &= "  A.paccd_id, "
            varSQL &= "  B.pacc_id, "
            varSQL &= "  A.paccd_stat, "
            varSQL &= "  A.paccd_date, "
            varSQL &= "  A.srv_id, "
            varSQL &= "  C.srv_name, "
            varSQL &= "  C.srv_hostname, "
            varSQL &= "  A.acc_id, "
            varSQL &= "  D.acc_name, "
            varSQL &= "  D.acc_domain, "
            varSQL &= "  D.acc_pass, "
            varSQL &= "  A.net_id, "
            varSQL &= "  E.net_ip, "
            varSQL &= "  E.net_nat, "
            varSQL &= "  A.pacc_id, "
            varSQL &= "  B.pacc_date_start, "
            varSQL &= "  B.pacc_stat, "
            varSQL &= "  B.pacc_date_end, "
            varSQL &= "  F.osys_rdesktop "
            varSQL &= "FROM "
            varSQL &= "  provider_access_det A "
            varSQL &= "  LEFT OUTER JOIN provider_access B ON A.pacc_id = B.pacc_id "
            varSQL &= "  LEFT OUTER JOIN server C ON A.srv_id = C.srv_id "
            varSQL &= "  LEFT OUTER JOIN account D ON A.acc_id = D.acc_id "
            varSQL &= "  LEFT OUTER JOIN network E ON A.net_id = E.net_id "
            varSQL &= "  LEFT OUTER JOIN operative_system F ON F.osys_id = C.osys_id "
            varSQL &= "WHERE A.paccd_stat = 1 "
            varSQL &= String.Format("AND B.usu_id = {0} ", G_USER_ID)
            varSQL &= "AND GETDATE() BETWEEN B.pacc_date_start AND B.pacc_date_end "
            varSQL &= "AND B.pacc_stat = 1 "

            _DataTable = dbSQL.fncSelect(varSQL)

            If _DataTable.Rows.Count > 0 Then
                G_SESSION_ID = _DataTable.Rows(0).Item("pacc_id")
                lblTime.Text = _DataTable.Rows(0).Item("pacc_date_end")
                _TimeRemain = Now().Subtract(lblTime.Text)
                If Math.Abs(CInt(Math.Floor(_TimeRemain.Hours)) Mod 60) = 0 And _
                   Math.Abs(CInt(Math.Floor(_TimeRemain.TotalMinutes)) Mod 60) <= 10 Then
                    lblTime.ForeColor = Color.Red
                ElseIf Math.Abs(CInt(Math.Floor(_TimeRemain.Hours)) Mod 60) = 0 And _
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

    Private Sub execValidaControles()
        Try
            Dim _ListControl As New List(Of Control)
            For Each _Control As Control In SplitPanel2.Controls
                Dim _Node As RadTreeNode() = tvRemotes.FindNodes(_Control.Name)
                If Not _Node.Length > 0 Then
                    _ListControl.Add(_Control)
                End If
            Next
            For Each _Item As Control In _ListControl
                SplitPanel2.Controls.RemoveByKey(_Item.Name)
            Next
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execIconos()
        Try
            For Each _row As DataRow In _DataTable.Rows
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
        For Each kvp As KeyValuePair(Of String, SshClient) In _SshClients
            Try
                If kvp.Value.IsConnected Then kvp.Value.Disconnect()
                kvp.Value.Dispose()
            Catch
            End Try
        Next
        _SshClients.Clear()
        Application.Exit()
    End Sub

    Private Sub FrmTerminalServer_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
    End Sub

    Private Sub FrmTerminalServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
            SplitPanel2.Controls.Add(lblMessage)
            lblMessage.Width = SplitPanel2.Width
            lblMessage.Height = SplitPanel2.Height
            lblMessage.Location = New Point(0, 0)
            lblMessage.Text = ""
            lblMessage.TextAlign = ContentAlignment.MiddleCenter
            lblMessage.Anchor = AnchorStyles.Bottom And AnchorStyles.Left And AnchorStyles.Right And AnchorStyles.Top
            Dim varVersion As String = String.Format(
                "<html><b>Versión:</b> {0} | <b>Usuario:</b> {1} | <b>Nombre:</b> {2} | <b>PC:</b> {3} | <b>IP:</b> {4}</html>",
                Version_Aplicacion, G_USER_LOGIN, G_USER_NAME, My.Computer.Name, dbSQL.fncGetIp)
            lblVersion.Text = varVersion
            CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
            generaImageList()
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

    Private Sub axMsTscAx_OnDisconnected(sender As Object, e As AxMSTSCLib.IMsTscAxEvents_OnDisconnectedEvent)
        Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
        If _Node.Length > 0 Then
            _Node(0).Image = My.Resources.computer_network_delete216x16
        End If
    End Sub

    Private Sub axMsTscAx_OnConnected(sender As Object, e As EventArgs)
        Dim control As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = CType(sender, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
        Dim _Node As RadTreeNode() = tvRemotes.FindNodes(control.Name)
        If Not IsNothing(_Node) Then
            _Node(0).Image = My.Resources.computer_network_green16x16
            Me.Text = "Terminal Services (" & control.Name & ") Session ID (" & G_SESSION_ID & ")"
        End If
    End Sub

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
    ''' Crea control RDP y conecta a servidor Windows
    ''' </summary>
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
            _RDPClient.AdvancedSettings2.RDPPort = 3389
            _RDPClient.AdvancedSettings2.ContainerHandledFullScreen = 0
            _RDPClient.AdvancedSettings2.SmartSizing = True
            _RDPClient.AdvancedSettings5.ConnectionBarShowMinimizeButton = False
            _RDPClient.AdvancedSettings5.ConnectionBarShowRestoreButton = True
            _RDPClient.AdvancedSettings6.ConnectToAdministerServer = True
            _RDPClient.AdvancedSettings7.SmartSizing = True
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
    ''' Crea terminal SSH y conecta a servidor Linux usando SSH.NET
    ''' La conexion corre en Task.Run para no bloquear la UI
    ''' </summary>
    Private Async Sub NuevaConsola(ByVal _Name As String, ByVal _Ip As String, ByVal _user As String, ByVal _Password As String, Optional ByVal _Port As String = "22")
        Try
            If SplitPanel2.Controls.Find(_Name, True).Length > 0 Then
                MuestraActivo(_Name)
                Exit Sub
            End If

            Dim txtTerminal As New RichTextBox()
            txtTerminal.Name = _Name
            txtTerminal.Dock = DockStyle.Fill
            txtTerminal.BackColor = Color.Black
            txtTerminal.ForeColor = Color.LimeGreen
            txtTerminal.Font = New Font("Consolas", 10)
            txtTerminal.ReadOnly = True
            txtTerminal.ScrollBars = RichTextBoxScrollBars.Vertical
            txtTerminal.Text = String.Format("Conectando a {0} ({1})..." & vbCrLf, _Name, _Ip)
            SplitPanel2.Controls.Add(txtTerminal)
            txtTerminal.BringToFront()

            Dim _NodeConn As RadTreeNode() = tvRemotes.FindNodes(_Name)
            If _NodeConn.Length > 0 Then
                _NodeConn(0).Image = My.Resources.computers_network16x16
            End If

            Dim _sshClient As SshClient = Nothing
            Dim _shell As ShellStream = Nothing
            Dim _connectError As String = String.Empty

            Await Task.Run(Sub()
                Try
                    _sshClient = New SshClient(_Ip, CInt(_Port), _user, _Password)
                    _sshClient.ConnectionInfo.Timeout = TimeSpan.FromSeconds(15)
                    _sshClient.KeepAliveInterval = TimeSpan.FromSeconds(30)
                    _sshClient.Connect()
                    If _sshClient.IsConnected Then
                        _shell = _sshClient.CreateShellStream("xterm", 120, 30, 800, 600, 4096)
                    End If
                Catch ex As Exception
                    _connectError = ex.Message
                End Try
            End Sub)

            If Not String.IsNullOrEmpty(_connectError) OrElse _sshClient Is Nothing OrElse Not _sshClient.IsConnected Then
                txtTerminal.ForeColor = Color.Red
                txtTerminal.Text = String.Format("Error al conectar con {0} ({1}):{2}{3}", _Name, _Ip, vbCrLf, _connectError)
                Dim _NodeErr As RadTreeNode() = tvRemotes.FindNodes(_Name)
                If _NodeErr.Length > 0 Then
                    _NodeErr(0).Image = My.Resources.computer_network_delete216x16
                End If
                Exit Sub
            End If

            If _SshClients.ContainsKey(_Name) Then
                _SshClients(_Name) = _sshClient
            Else
                _SshClients.Add(_Name, _sshClient)
            End If

            txtTerminal.Text = String.Format("Conectado a {0} ({1})" & vbCrLf, _Name, _Ip)
            txtTerminal.ReadOnly = False

            AddHandler txtTerminal.KeyPress, Sub(s As Object, ke As KeyPressEventArgs)
                Try
                    If _shell IsNot Nothing AndAlso _sshClient.IsConnected Then
                        _shell.Write(ke.KeyChar.ToString())
                        ke.Handled = True
                    End If
                Catch
                End Try
            End Sub

            Dim _NodeOk As RadTreeNode() = tvRemotes.FindNodes(_Name)
            If _NodeOk.Length > 0 Then
                _NodeOk(0).Image = My.Resources.console16x16
            End If
            Me.Text = String.Format("Terminal Services ({0}) Session ID ({1})", _Name, G_SESSION_ID)

            Await Task.Run(Sub()
                Try
                    Do While _sshClient.IsConnected
                        If _shell IsNot Nothing Then
                            Dim output As String = _shell.Read()
                            If Not String.IsNullOrEmpty(output) Then
                                Me.Invoke(Sub()
                                    txtTerminal.AppendText(output)
                                    txtTerminal.ScrollToCaret()
                                End Sub)
                            End If
                        End If
                        Threading.Thread.Sleep(100)
                    Loop
                Catch
                End Try
                Me.Invoke(Sub()
                    Dim _NodeDisc As RadTreeNode() = tvRemotes.FindNodes(_Name)
                    If _NodeDisc.Length > 0 Then
                        _NodeDisc(0).Image = My.Resources.computer_network_delete216x16
                    End If
                    txtTerminal.AppendText(vbCrLf & "--- Sesion cerrada ---")
                    txtTerminal.ReadOnly = True
                End Sub)
            End Sub)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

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

    Private Sub CierraConexion(ByVal _Name As String)
        Try
            If _SshClients.ContainsKey(_Name) Then
                Try
                    If _SshClients(_Name).IsConnected Then _SshClients(_Name).Disconnect()
                    _SshClients(_Name).Dispose()
                Catch
                End Try
                _SshClients.Remove(_Name)
            End If
            If SplitPanel2.Controls.ContainsKey(_Name) Then
                Dim ctrl As Control = SplitPanel2.Controls(_Name)
                If ctrl.GetType() Is GetType(AxMSTSCLib.AxMsRdpClient9NotSafeForScripting) Then
                    Dim rdp As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting = DirectCast(ctrl, AxMSTSCLib.AxMsRdpClient9NotSafeForScripting)
                    If rdp.Connected.ToString() = "1" Then rdp.Disconnect()
                End If
                SplitPanel2.Controls.RemoveByKey(_Name)
            End If
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvRemotes_MouseDown(sender As Object, e As MouseEventArgs) Handles tvRemotes.MouseDown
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
            varSqlCampos &= " usu_id, srv_id, acc_id, net_id, paud_ip, paud_hostname, paud_date "
            varSqlValores &= String.Format("{0}, {1}, {2}, {3}, ", G_USER_ID, _IDServer, _IDAcc, _IDNet)
            varSqlValores &= "CONVERT(char(15), CONNECTIONPROPERTY('client_net_address')), HOST_NAME(), GETDATE() "
            dbSQL.transaccionInicia()
            dbSQL.fncInsert("provider_audit", varSqlCampos, varSqlValores, clSQL.opcion.no)
            dbSQL.transaccionTermina()
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub AjustarResolucion(ByVal _name As String)
    End Sub

    Private Sub srvConectar_Click(sender As Object, e As EventArgs) Handles srvConectar.Click
        Conectar(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub srvDesconectar_Click(sender As Object, e As EventArgs) Handles srvDesconectar.Click
        CierraConexion(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub srvAjusPantalla_Click(sender As Object, e As EventArgs) Handles srvAjusPantalla.Click
        AjustarResolucion(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        CargaDatos()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            CargaDatos()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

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

    Private Sub EliminaControlAxMSTSC(ByVal _name As String)
        Try
            If SplitPanel2.Controls.ContainsKey(_name) Then
                SplitPanel2.Controls.RemoveByKey(_name)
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
    End Sub

    Private Sub btnUndock_Click(sender As Object, e As EventArgs) Handles btnUndock.Click
        execUndock()
    End Sub

    Private Sub btnResize_Click(sender As Object, e As EventArgs) Handles btnResize.Click
        AjustarResolucion(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub execUndock()
        Dim _Undock As New FrmTerminalServerUndock
        _Undock.Show()
    End Sub

    Private Sub srvUndock_Click(sender As Object, e As EventArgs) Handles srvUndock.Click
        execUndock()
    End Sub

    Private Sub srvFullScreen_Click(sender As Object, e As EventArgs) Handles srvFullScreen.Click
        execFullScreen()
    End Sub

    Private Sub consConectar_Click(sender As Object, e As EventArgs) Handles consConectar.Click
        Conectar(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub consDesconectar_Click(sender As Object, e As EventArgs) Handles consDesconectar.Click
        CierraConexion(tvRemotes.SelectedNode.Name)
    End Sub

    Private Sub tvRemotes_NodeCheckedChanged(sender As Object, e As TreeNodeCheckedEventArgs) Handles tvRemotes.NodeCheckedChanged
        MsgBox("Test")
    End Sub

End Class