Imports MSTSCLib
Imports System.Security
Imports System.IO
Imports System.Windows.Forms
Imports System.Drawing
Imports System.Xml
Imports System.Threading
Imports Rebex.TerminalEmulation
Imports Rebex.Net
Imports Renci.SshNet

Public Class frmRPDAdm
    Private _DataTable As New DataTable
    Private _ImageList As New ImageList
    Private _Menu As ContextMenuStrip
    Private _MenuServer As ContextMenuStrip
    Private _MenuServerTmp As ContextMenuStrip
    Private oRDP As New clRDP
    Private _NodeName As String = String.Empty
    Private _NodeExistFlag As Boolean = False
    'Private _Ssh As New List(Of Ssh)

    ''' <summary>
    ''' Metodo para generar el menu segun el nodo que se seleccione
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GeneraMenuPadre()
        _Menu = New ContextMenuStrip
        'Menu para agregar un nuevo grupo
        Dim miNuevoGrupo As New ToolStripMenuItem("Nuevo Grupo")
        AddHandler miNuevoGrupo.Click, AddressOf gprNuevoGrupo
        _Menu.Items.Add(miNuevoGrupo)
        'Menu para conectar al grupo
        Dim miConectarGrupo As New ToolStripMenuItem("Conectar Grupo")
        AddHandler miConectarGrupo.Click, AddressOf grpConectarGrupo
        _Menu.Items.Add(miConectarGrupo)
        'Menu para desconectar del grupo
        Dim miDesconectarGrupo As New ToolStripMenuItem("Desconectar Grupo")
        AddHandler miDesconectarGrupo.Click, AddressOf grpDesconectaGrupo
        _Menu.Items.Add(miDesconectarGrupo)
        'Menu para renombrar Grupo
        Dim miRenombrarGrupo As New ToolStripMenuItem("Renombrar Grupo")
        AddHandler miRenombrarGrupo.Click, AddressOf grpRenombraGrupo
        _Menu.Items.Add(miRenombrarGrupo)
        'Menu para eliminar Grupo
        Dim miEliminarGrupo As New ToolStripMenuItem("Eliminar Grupo")
        AddHandler miEliminarGrupo.Click, AddressOf grpEliminaGrupo
        _Menu.Items.Add(miEliminarGrupo)
    End Sub

    Private Sub GeneraMenuServer()
        _MenuServer = New ContextMenuStrip
        'Menu para conectar al servidor
        Dim _conectarServer As New ToolStripMenuItem("Conectar")
        AddHandler _conectarServer.Click, AddressOf srvConectar
        _MenuServer.Items.Add(_conectarServer)
        'Menu para desconectar del servidor
        Dim _Desconectar As New ToolStripMenuItem("Desconectar")
        AddHandler _Desconectar.Click, AddressOf srvDesconectarServer
        _MenuServer.Items.Add(_Desconectar)
        'Menu para Ajustar la pantalla
        Dim _AjustaPantalla As New ToolStripMenuItem("Ajustar Pantalla")
        AddHandler _AjustaPantalla.Click, AddressOf srvAjustaPantalla
        _MenuServer.Items.Add(_AjustaPantalla)
        'Menu para Pantalla completa
        Dim _PantallaCompleta As New ToolStripMenuItem("Pantalla Completa")
        AddHandler _PantallaCompleta.Click, AddressOf srvPantallaCompleta
        _MenuServer.Items.Add(_PantallaCompleta)
        'Menu para eliminar el servidor del arbol
        'Dim _UnDockServer As New ToolStripMenuItem("Desacoplar")
        'AddHandler _UnDockServer.Click, AddressOf srvUnDock
        '_MenuServer.Items.Add(_UnDockServer)
        'Menu para eliminar el servidor del arbol
        Dim _eliminarServer As New ToolStripMenuItem("Quitar Servidor")
        AddHandler _eliminarServer.Click, AddressOf srvEliminaServidor
        _MenuServer.Items.Add(_eliminarServer)

    End Sub

    Private Sub generaImageList()
        Try

            _ImageList.Images.Add(RDP_STAT_DISCONECT, My.Resources.computerdisabled)
            _ImageList.Images.Add(RDP_STAT_CONECT, My.Resources.computer_network_green16x16)
            _ImageList.Images.Add(RDP_STAT_SELECT, My.Resources.computer_network_ok216x16)
            _ImageList.Images.Add(RDP_STAT_CONECTING, My.Resources.computer_network_warn16x16)
            _ImageList.Images.Add(RDP_STAT_PARENT, My.Resources.computers_network16x16)
            _ImageList.Images.Add(RDP_STAT_CONECT_LN, My.Resources.console16x16)
            _ImageList.Images.Add(RDP_STAT_SELECT_LN, My.Resources.console_accept16x16)
            tvRemotes.ImageList = _ImageList
            tvRemotestmp.ImageList = _ImageList
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para agregar Servidores desde el administrador
    ''' </summary>
    ''' <param name="_ID"></param>
    ''' <param name="_Name"></param>
    ''' <param name="_IP"></param>
    ''' <param name="_Usuario"></param>
    ''' <param name="_Password"></param>
    ''' <param name="_Linux"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AddServer(ByVal _ID As Integer, ByVal _Name As String, ByVal _IP As String, ByVal _Usuario As String, ByVal _Password As String, ByVal _Linux As Boolean) As Boolean
        Try
            Dim n As TreeNode
            _NodeExistFlag = False

            For Each n In tvRemotes.Nodes
                PrintRecursive(n, _Name)
                If _NodeExistFlag Then
                    tvRemotes.SelectedNode = n
                    Me.BringToFront()
                End If
            Next

            For Each n In tvRemotestmp.Nodes
                PrintRecursive(n, _Name)
                If _NodeExistFlag Then
                    tvRemotes.SelectedNode = n
                    Me.BringToFront()
                End If
            Next

            If G_FILE_RDP_XML.Length > 0 Then
                'Agregamos el nodo al treeview
                If Not _NodeExistFlag Then
                    'Agregamos el nodo al XML
                    oRDP.ID = _ID
                    oRDP.Nombre = _Name
                    oRDP.IP = _IP
                    oRDP.User = _Usuario
                    oRDP.Password = _Password
                    oRDP.Parent = ""
                    oRDP.Linux = _Linux
                    oRDP.Container = False
                    oRDP.InsertarServer(G_FILE_RDP_XML)
                    tvRemotes.Nodes.Add(_ID.ToString, _Name, RDP_STAT_DISCONECT, RDP_STAT_DISCONECT).Tag = "1"
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Private Sub PrintRecursive(ByVal n As TreeNode, ByVal _Name As String)
        Try
            System.Diagnostics.Debug.WriteLine(n.Text)
            If n.Text = _Name Then
                _NodeExistFlag = True

                Exit Sub
            End If

            Dim aNode As TreeNode
            For Each aNode In n.Nodes
                PrintRecursive(aNode, _Name)
            Next
        Catch ex As Exception
            _NodeExistFlag = True
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execCargaWorkGroup()
        Try
            Dim varSQL As String = String.Empty
            varSQL &= "SELECT ISNULL(( "
            varSQL &= "		   SELECT "
            varSQL &= "           		B.wgr_name + ';' "
            varSQL &= "           FROM "
            varSQL &= "           		workgroup_usuario A "
            varSQL &= "           	LEFT OUTER JOIN "
            varSQL &= "           		workgroup B "
            varSQL &= "           	ON "
            varSQL &= "           		A.wgr_id = B.wgr_id "
            varSQL &= "           	WHERE usu_id = " & G_USER_ID
            varSQL &= "For XML PATH ('')), '') as encontrado "
            G_USER_WORKGROUP = dbSQL.fncRetornaValor(varSQL)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub frmRPDAdmvb_Load(sender As Object, e As EventArgs) Handles Me.Load
        generaImageList()
        'Rebex.Licensing.Key = "==ArLzaKqQztcslVHgjnNWX1SbA3Xh88CDd6qrTSHb/rkE=="
        'Este label es que se muestra si no existe el control de escritorio remoto
        lblMessage.Width = SplitContainer1.Panel2.Width
        lblMessage.Height = SplitContainer1.Panel2.Height
        lblMessage.Location = New Point(0, 0)
        lblMessage.Text = ""

        'Creamos archivo temporal
        CreateFileXmlTmp()

        Me.WindowState = FormWindowState.Maximized

        SplitContainer2.SplitterDistance = SplitContainer1.Panel1.Height - ToolStrip2.Height
        ToolStripButton1.Tag = 1
        ToolStripButton1.Image = My.Resources.Plus

        If G_FILE_RDP_XML.Length = 0 Then
            If oRDP.GrabaXML(G_FILE_RDP_XML) Then
                oRDP.CargatreeView(tvRemotes, G_FILE_RDP_XML)
                tvRemotes.ExpandAll()
            Else
                Exit Sub
            End If
        Else
            If File.Exists(G_FILE_RDP_XML) Then
                oRDP.CargatreeView(tvRemotes, G_FILE_RDP_XML)
                tvRemotes.ExpandAll()
            Else
                G_FILE_RDP_XML = String.Empty
                If oRDP.GrabaXML(G_FILE_RDP_XML) Then
                    oRDP.CargatreeView(tvRemotes, G_FILE_RDP_XML)
                    tvRemotes.ExpandAll()
                Else
                    Exit Sub
                End If
            End If
        End If

            tvRemotes.ContextMenuStrip = _Menu


    End Sub

#Region "Menu Grupo"
    ''' <summary>
    ''' Metodo para Agregar un Nuevo grupo al arbol
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub gprNuevoGrupo()
        NuevoGrupo()
    End Sub
    ''' <summary>
    ''' Metodo para Conectar al grupo completo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub grpConectarGrupo()
        Dim _nodeParent As TreeNodeCollection = tvRemotes.Nodes(_NodeName).Nodes
        If _nodeParent.Count > 0 Then
            For Each _node As TreeNode In _nodeParent
                _NodeName = _node.Name
                srvConectarServer(G_FILE_RDP_XML)
            Next
        End If
    End Sub
    ''' <summary>
    ''' Metodo para desconectar el grupo completo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub grpDesconectaGrupo()
        Dim _nodeParent As TreeNodeCollection = tvRemotes.Nodes(_NodeName).Nodes
        If _nodeParent.Count > 0 Then
            For Each _node As TreeNode In _nodeParent
                _NodeName = _node.Name
                srvDesconectarServer()
            Next
        End If
    End Sub

    ''' <summary>
    ''' Metodo para renombrar el nombre del grupo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub grpRenombraGrupo()
        If tvRemotes.SelectedNode IsNot Nothing Then
            tvRemotes.LabelEdit = True
            tvRemotes.SelectedNode.BeginEdit()
        End If
    End Sub
    ''' <summary>
    ''' Metodo para eliminar el grupo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub grpEliminaGrupo()
        Try
            If tvRemotes.SelectedNode IsNot Nothing Then
                Dim _result As Integer = MsgBox("Esta seguro de eliminar el Grupo?", MsgBoxStyle.YesNo, "Alerta!")
                If _result = DialogResult.Yes Then
                    For Each _node As TreeNode In tvRemotes.SelectedNode.Nodes
                        oRDP.ID = _node.Name
                        oRDP.EliminarServer(G_FILE_RDP_XML)
                    Next
                    tvRemotes.SelectedNode.Remove()
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
#End Region

#Region "Menu Server"

    Private Sub srvConectar()
        Try
            srvConectarServer(G_FILE_RDP_XML)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Conectar a un servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvConectarServer(ByVal _File As String)
        Try
            oRDP.BuscaID(_NodeName, _File)
            'validamos si el nodo es windows o linux
            If Not SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then
                execAuditoria(oRDP.ID, 0, 0)
                If Not oRDP.Linux Then
                    'Si es windows 
                    NuevoRDP(oRDP.ID, oRDP.Nombre, oRDP.IP, oRDP.User, dbEncrypt.Decrypt(oRDP.Password))
                Else
                    NuevaConsola(oRDP.ID, oRDP.IP, oRDP.User, dbEncrypt.Decrypt(oRDP.Password))
                End If
            Else
                CType(SplitContainer1.Panel2.Controls(_NodeName), Control).BringToFront()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para desconectar el servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvDesconectarServer()
        Try
            If _NodeName.Length > 0 Then
                If SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then
                    If SplitContainer1.Panel2.Controls(_NodeName).GetType = GetType(AxMSTSCLib.AxMsRdpClient9NotSafeForScripting) Then
                        If DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                            DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Disconnect()
                        End If
                        SplitContainer1.Panel2.Controls.RemoveByKey(_NodeName)
                    Else

                        'For x As Integer = 0 To _Ssh.Count - 1
                        '    If _Ssh(x).LocalEndPoint.ToString = DirectCast(SplitContainer1.Panel2.Controls(_NodeName), TerminalControl).Tag Then
                        '        _Ssh(x).Disconnect()
                        '        _Ssh.RemoveAt(x)
                        '        DirectCast(SplitContainer1.Panel2.Controls(_NodeName), TerminalControl).Unbind()
                        '        SplitContainer1.Panel2.Controls.RemoveByKey(_NodeName)
                        '        Exit For
                        '    End If
                        'Next
                    End If
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para eliminar el servidor del arbol
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvEliminaServidor()
        Try
            If tvRemotes.SelectedNode IsNot Nothing Then
                If tvRemotes.SelectedNode.Tag = 1 Then

                    If SplitContainer1.Panel2.Controls.ContainsKey(tvRemotes.SelectedNode.Name) Then
                        If DirectCast(SplitContainer1.Panel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                            DirectCast(SplitContainer1.Panel2.Controls(tvRemotes.SelectedNode.Name), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Disconnect()
                        End If

                        SplitContainer1.Panel2.Controls.RemoveByKey(tvRemotes.SelectedNode.Name)
                    End If

                    oRDP.ID = tvRemotes.SelectedNode.Name
                    oRDP.EliminarServer(G_FILE_RDP_XML)
                    tvRemotes.SelectedNode.Remove()
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para activar la pantalla Completa
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvPantallaCompleta()
        Try
            If SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then
                If SplitContainer1.Panel2.Controls(_NodeName).GetType = GetType(AxMSTSCLib.AxMsRdpClient9NotSafeForScripting) Then
                    DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Reconnect(CUInt(Size.Width), CUInt(Size.Height))
                    DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).FullScreen = True
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para ajustar la pantalla
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvAjustaPantalla()
        Try
            If SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then
                If SplitContainer1.Panel2.Controls(_NodeName).GetType = GetType(AxMSTSCLib.AxMsRdpClient9NotSafeForScripting) Then
                    DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Reconnect(CUInt(SplitContainer1.Panel2.Width), CUInt(SplitContainer1.Panel2.Height))
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' metodo para desacoplar el control a una nueva ventana
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvUnDock()
        Try

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

#End Region

    Private Sub NuevoGrupo()
        Try
            Dim _Node As New TreeNode
            _Node.Text = "Nuevo Grupo"
            _Node.Name = "Nuevo Grupo"
            _Node.Tag = 0
            _Node.ImageKey = RDP_STAT_PARENT
            _Node.SelectedImageKey = RDP_STAT_PARENT
            tvRemotes.LabelEdit = True
            tvRemotes.Nodes.Add(_Node)
            _Node.BeginEdit()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function ExisteControl(ByVal _Name As String) As Boolean
        Try
            Dim flag As Boolean = False

            If SplitContainer1.Panel2.Controls.ContainsKey(_Name) Then
                SplitContainer1.Panel2.Controls(_Name).BringToFront()
                flag = True
            End If
            Return flag
        Catch ex As Exception
            Return False
        End Try
    End Function

#Region "Commandos del RDP"

    ''' <summary>
    ''' Evento que se activa cuando un control MSTSC se desconecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub axMsTscAx_OnDisconnected(sender As Object, e As AxMSTSCLib.IMsTscAxEvents_OnDisconnectedEvent)
        Try
            Dim _name As String = CType(sender, Control).Name

            Dim _Node As TreeNode()

            If NodeExists(_name) Then
                _Node = tvRemotes.Nodes.Find(_name, True)
            Else
                _Node = tvRemotestmp.Nodes.Find(_name, True)
            End If

            If _Node.Length > 0 Then
                'tvRemotes.SelectedNode = _Node(0)
                _Node(0).ImageKey = RDP_STAT_DISCONECT
                _Node(0).SelectedImageKey = RDP_STAT_DISCONECT
                SplitContainer1.Panel2.Controls.RemoveByKey(_name)
            End If
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo que se activa cuando un control MSTSC se conecta
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub axMsTscAx_OnConnected(sender As Object, e As EventArgs)
        Try
            Dim _name As String = CType(sender, Control).Name
            Dim _Node As TreeNode()

            If NodeExists(_name) Then
                _Node = tvRemotes.Nodes.Find(_name, True)
            Else
                _Node = tvRemotestmp.Nodes.Find(_name, True)
            End If


            If _Node.Length > 0 Then
                'tvRemotes.SelectedNode = _Node(0)
                _Node(0).ImageKey = RDP_STAT_CONECT
                _Node(0).SelectedImageKey = RDP_STAT_SELECT


            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    ''' <summary>
    ''' Metodo que se activa cuando el control Terminal se desconecta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Terminal_OnDisconnected(sender As Object, e As EventArgs)
        Dim _name As String = CType(sender, Control).Name

        Dim _Node As TreeNode()

        If NodeExists(_name) Then
            _Node = tvRemotes.Nodes.Find(_name, True)
        Else
            _Node = tvRemotestmp.Nodes.Find(_name, True)
        End If

        If _Node.Length > 0 Then
            'tvRemotes.SelectedNode = _Node(0)
            _Node(0).ImageKey = RDP_STAT_DISCONECT
            _Node(0).SelectedImageKey = RDP_STAT_DISCONECT
            SplitContainer1.Panel2.Controls.RemoveByKey(_name)
        End If
        lblMessage.Text = String.Format("Desconectado... {0}", _name)
        ClearMemory()
    End Sub

    ''' <summary>
    ''' Metodo para saber si un nodo existe
    ''' </summary>
    ''' <param name="strKey">Nombre del nodo</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NodeExists(ByVal strKey As String) As Boolean
        Dim Node() As TreeNode
        Node = tvRemotes.Nodes.Find(strKey, True)
        If Node.Length > 0 Then
            Return True
        Else
            Return False
        End If
    End Function


    ''' <summary>
    ''' Evento que crear el control y conecta al servidor
    ''' </summary>
    ''' <param name="_Name"></param>
    ''' <param name="_IP"></param>
    ''' <param name="_Usuario"></param>
    ''' <param name="_Password"></param>
    ''' <remarks></remarks>
    Public Sub NuevoRDP(ByVal _ID As Integer, ByVal _Name As String, ByVal _IP As String, ByVal _Usuario As String, ByVal _Password As String)
        Try
            Dim _RDPClient As AxMSTSCLib.AxMsRdpClient9NotSafeForScripting
            _RDPClient = New AxMSTSCLib.AxMsRdpClient9NotSafeForScripting()

            SplitContainer1.Panel2.Controls.Add(_RDPClient)

            AddHandler _RDPClient.OnDisconnected, AddressOf axMsTscAx_OnDisconnected
            AddHandler _RDPClient.OnConnected, AddressOf axMsTscAx_OnConnected

            DirectCast(_RDPClient, System.ComponentModel.ISupportInitialize).BeginInit()
            _RDPClient.Dock = DockStyle.Fill
            _RDPClient.Enabled = True
            _RDPClient.Name = _ID
            '_RDPClient.Name = _Name

            _RDPClient.DesktopWidth = SplitContainer1.Panel2.Width
            _RDPClient.DesktopHeight = SplitContainer1.Panel2.Height

            _RDPClient.Size = New Size(SplitContainer1.Panel2.Width, SplitContainer1.Panel2.Height)
            _RDPClient.Location = New Point(0, 0)
            _RDPClient.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top

            'Puerto para la conexion de RD
            _RDPClient.AdvancedSettings2.RDPPort = 3389
            _RDPClient.AdvancedSettings2.ContainerHandledFullScreen = 0
            _RDPClient.AdvancedSettings2.SmartSizing = True

            'Parametros para la barra en pantalla completa
            _RDPClient.AdvancedSettings5.ConnectionBarShowMinimizeButton = False

            _RDPClient.AdvancedSettings5.ConnectionBarShowRestoreButton = True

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

            '-------------------------------------------------------------






            '-------------------------------------------------------------

            _RDPClient.FullScreenTitle = String.Format("{0} ({1})", _Name, _IP)
            Me.Text = String.Format("{0} ({1})", _Name, _IP)
            'Fin

            _RDPClient.ConnectedStatusText = String.Format("Conectado con {0} ({1})", _Name, _IP)
            _RDPClient.ConnectingText = String.Format("Conectando con {0} ({1})", _Name, _IP)
            _RDPClient.DisconnectedText = String.Format("Desconectado de {0} ({1})", _Name, _IP)

            _RDPClient.TabStop = False

            DirectCast(_RDPClient, System.ComponentModel.ISupportInitialize).EndInit()

            _RDPClient.Server = _IP
            _RDPClient.UserName = _Usuario.ToLower
            Dim secured As IMsTscNonScriptable = DirectCast(_RDPClient.GetOcx(), IMsTscNonScriptable)
            secured.ClearTextPassword = _Password

            _RDPClient.Connect()
            _RDPClient.BringToFront()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub NuevaConsola(ByVal _Name As String, ByVal _Ip As String, ByVal _user As String, ByVal _Password As String, Optional ByVal _Port As String = "22")
    Try
        ' Si ya existe el control, solo mostrar
        If SplitContainer1.Panel2.Controls.Find(_Name, True).Length > 0 Then
            SplitContainer1.Panel2.Controls(_Name).BringToFront()
            Exit Sub
        End If

        ' Actualizar icono del nodo a "conectando"
        Dim _Node As TreeNode()
        If NodeExists(_Name) Then
            _Node = tvRemotes.Nodes.Find(_Name, True)
        Else
            _Node = tvRemotestmp.Nodes.Find(_Name, True)
        End If
        If _Node.Length > 0 Then
            _Node(0).ImageKey = RDP_STAT_CONECT_LN
            _Node(0).SelectedImageKey = RDP_STAT_SELECT_LN
        End If

        ' Crear terminal visual estilo consola
        Dim txtTerminal As New RichTextBox()
        txtTerminal.Name = _Name
        txtTerminal.Dock = DockStyle.Fill
        txtTerminal.BackColor = Color.Black
        txtTerminal.ForeColor = Color.LimeGreen
        txtTerminal.Font = New Font("Consolas", 10)
        txtTerminal.ReadOnly = True
        txtTerminal.ScrollBars = RichTextBoxScrollBars.Vertical
        txtTerminal.Text = String.Format("Conectando a {0} ({1})..." & vbCrLf, _Name, _Ip)
        SplitContainer1.Panel2.Controls.Add(txtTerminal)
        txtTerminal.BringToFront()
        lblMessage.Text = String.Format("Conectando... {0}", _Ip)

        Dim _sshClient As SshClient = Nothing
        Dim _shell As ShellStream = Nothing
        Dim _connectError As String = String.Empty

        ' Conectar en hilo separado — NO bloquea la UI
        Task.Run(Async Function()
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

            Me.Invoke(Sub()
                If Not String.IsNullOrEmpty(_connectError) OrElse _sshClient Is Nothing OrElse Not _sshClient.IsConnected Then
                    txtTerminal.ForeColor = Color.Red
                    txtTerminal.Text = String.Format("Error al conectar con {0} ({1}):{2}{3}", _Name, _Ip, vbCrLf, _connectError)
                    lblMessage.Text = String.Format("Error al conectar con {0}", _Ip)
                    If _Node.Length > 0 Then _Node(0).ImageKey = RDP_STAT_DISCONECT
                    Return
                End If

                txtTerminal.Text = String.Format("Conectado a {0} ({1})" & vbCrLf, _Name, _Ip)
                txtTerminal.ReadOnly = False
                lblMessage.Text = String.Format("Conectado a {0}", _Ip)

                AddHandler txtTerminal.KeyPress, Sub(s As Object, ke As KeyPressEventArgs)
                    Try
                        If _shell IsNot Nothing AndAlso _sshClient.IsConnected Then
                            _shell.Write(ke.KeyChar.ToString())
                            ke.Handled = True
                        End If
                    Catch
                    End Try
                End Sub
            End Sub)

            ' Leer output del servidor continuamente
            Try
                Do While _sshClient IsNot Nothing AndAlso _sshClient.IsConnected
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
                If _Node.Length > 0 Then _Node(0).ImageKey = RDP_STAT_DISCONECT
                txtTerminal.AppendText(vbCrLf & "--- Sesion cerrada ---")
                txtTerminal.ReadOnly = True
                lblMessage.Text = String.Format("Desconectado de {0}", _Name)
            End Sub)
        End Function)

    Catch ex As Exception
        lblMessage.Text = String.Format("Error: {0}", ex.Message)
    End Try
End Sub

    Private Sub tvRemotes_AfterLabelEdit(sender As Object, e As NodeLabelEditEventArgs) Handles tvRemotes.AfterLabelEdit
        If NodeExists(e.Label) Then
            e.CancelEdit = True

            Dim _nodeParent As TreeNodeCollection = tvRemotes.Nodes(_NodeName).Nodes
            If _nodeParent.Count > 0 Then
                For Each _node As TreeNode In _nodeParent
                    _NodeName = _node.Name
                    oRDP.ID = _NodeName
                    oRDP.Parent = e.Label
                    oRDP.UpdateParent(G_FILE_RDP_XML)
                Next
            End If

        End If
    End Sub

    Private Sub tvRemotes_DragDrop(sender As Object, e As DragEventArgs) Handles tvRemotes.DragDrop
        'Check that there is a TreeNode being dragged
        If e.Data.GetDataPresent("System.Windows.Forms.TreeNode", _
              True) = False Then Exit Sub

        'Get the TreeView raising the event (incase multiple on form)
        Dim selectedTreeview As TreeView = CType(sender, TreeView)

        'Get the TreeNode being dragged
        Dim dropNode As TreeNode = _
              CType(e.Data.GetData("System.Windows.Forms.TreeNode"),  _
              TreeNode)

        'The target node should be selected from the DragOver event
        Dim targetNode As TreeNode = selectedTreeview.SelectedNode

        'If there is no targetNode add dropNode to the bottom of
        'the TreeView root nodes, otherwise add it to the end of
        'the dropNode child nodes
        If targetNode Is Nothing Then
            'selectedTreeview.Nodes.Add(dropNode)
        Else
            If dropNode.Tag = 1 And targetNode.Tag = 0 Then
                'Remove the drop node from its current location
                dropNode.Remove()
                targetNode.Nodes.Add(dropNode)
                'Colocamos el Parent
                oRDP.ID = dropNode.Name
                oRDP.Parent = targetNode.Text
                oRDP.UpdateParent(G_FILE_RDP_XML)
            End If
        End If
        'Ensure the newley created node is visible to
        'the user and select it
        dropNode.EnsureVisible()
        selectedTreeview.SelectedNode = dropNode
    End Sub

    Private Sub tvRemotes_DragEnter(sender As Object, e As DragEventArgs) Handles tvRemotes.DragEnter
        'See if there is a TreeNode being dragged
        If e.Data.GetDataPresent("System.Windows.Forms.TreeNode", True) Then
            'TreeNode found allow move effect
            e.Effect = DragDropEffects.Move
        Else
            'No TreeNode found, prevent move
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub tvRemotes_ItemDrag(sender As Object, e As ItemDragEventArgs) Handles tvRemotes.ItemDrag
        DoDragDrop(e.Item, DragDropEffects.Move)
    End Sub

    Private Sub tvRemotes_MouseUp(sender As Object, e As MouseEventArgs) Handles tvRemotes.MouseUp
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            Dim _Point As Point = New Point(e.X, e.Y)
            Dim _Nodo As TreeNode = tvRemotes.GetNodeAt(_Point)
            If Not IsNothing(_Nodo) Then
                _NodeName = _Nodo.Name
                If Not _Nodo.Tag = 1 Then
                    tvRemotes.SelectedNode = _Nodo
                    GeneraMenuPadre()
                    _Menu.Show(tvRemotes, _Point)
                Else
                    tvRemotes.SelectedNode = _Nodo
                    GeneraMenuServer()
                    _MenuServer.Show(tvRemotes, _Point)
                End If
            End If
        End If
    End Sub

    Private Sub NuevoGrupoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NuevoGrupoToolStripMenuItem.Click
        gprNuevoGrupo()
    End Sub

    Private Sub AbrirArchivoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AbrirArchivoToolStripMenuItem.Click
        Try
            'Abrimos el archivo donde esta guardada la Informacion
            G_FILE_RDP_XML = oRDP.SetXMLFile()
            'Cargamos el contenido del archivo en el treeview
            oRDP.CargatreeView(tvRemotes, G_FILE_RDP_XML)
            'Expandimos los nodos del treeview
            tvRemotes.ExpandAll()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvRemotes_DragOver(sender As Object, e As DragEventArgs) Handles tvRemotes.DragOver
        'Check that there is a TreeNode being dragged 
        If e.Data.GetDataPresent("System.Windows.Forms.TreeNode", _
               True) = False Then Exit Sub

        'Get the TreeView raising the event (incase multiple on form)
        Dim selectedTreeview As TreeView = CType(sender, TreeView)

        'As the mouse moves over nodes, provide feedback to 
        'the user by highlighting the node that is the 
        'current drop target
        Dim pt As Point = _
            CType(sender, TreeView).PointToClient(New Point(e.X, e.Y))
        Dim targetNode As TreeNode = selectedTreeview.GetNodeAt(pt)

        'See if the targetNode is currently selected, 
        'if so no need to validate again
        If Not (selectedTreeview.SelectedNode Is targetNode) Then
            'Select the    node currently under the cursor
            selectedTreeview.SelectedNode = targetNode

            'Check that the selected node is not the dropNode and
            'also that it is not a child of the dropNode and 
            'therefore an invalid target
            Dim dropNode As TreeNode = _
                CType(e.Data.GetData("System.Windows.Forms.TreeNode"),  _
                TreeNode)

            Do Until targetNode Is Nothing
                If targetNode Is dropNode Then
                    e.Effect = DragDropEffects.None
                    Exit Sub
                End If
                targetNode = targetNode.Parent
            Loop
        End If

        'Currently selected node is a suitable target
        e.Effect = DragDropEffects.Move

    End Sub

    Private Sub NuevoGrupoToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles NuevoGrupoToolStripMenuItem1.Click
        NuevoGrupo()
    End Sub

    Private Sub GrabarComoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GrabarComoToolStripMenuItem.Click
        'Grabamos el Archivo en otro lugar
        oRDP.GrabaXML(G_FILE_RDP_XML)
    End Sub

    Private Sub tvRemotes_NodeMouseDoubleClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles tvRemotes.NodeMouseDoubleClick
        'Validamos que el nodo no se container
        If tvRemotes.SelectedNode.Tag = 1 Then
            'Al momento de dar un doble clic coenctamos el nodo seleccionado
            _NodeName = tvRemotes.SelectedNode.Name
            srvConectarServer(G_FILE_RDP_XML)
        End If
    End Sub

    Private Sub OcultarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OcultarToolStripMenuItem.Click
        OcultarToolStripMenuItem.Checked = True
        MostrarToolStripMenuItem.Checked = False
        SplitContainer1.Panel1.Hide()
    End Sub

    Private Sub MostrarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MostrarToolStripMenuItem.Click
        OcultarToolStripMenuItem.Checked = False
        MostrarToolStripMenuItem.Checked = True
        SplitContainer1.Panel1.Show()
    End Sub

    Private Sub GuardarConfiguracionEnBaseDeDatosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GuardarConfiguracionEnBaseDeDatosToolStripMenuItem.Click
        Try

            Dim Text As String = String.Empty
            Dim File As New StreamReader(G_FILE_RDP_XML)
            Text = File.ReadToEnd

            If dbSQL.fncRegistroExiste("usu_id", "remote_desktop", "usu_id = " & G_USER_ID) Then
                'Update
                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("remote_desktop", "usu_id = " & G_USER_ID & ", rd_xml = '" & Text & "'", "usu_id = " & G_USER_ID, G_USER_ID, clSQL.opcion.no)
                dbSQL.transaccionTermina()
            Else
                'Insert
                dbSQL.transaccionInicia()
                dbSQL.fncInsert("remote_desktop", "usu_id, rd_xml", G_USER_ID & ", '" & Text & "'", clSQL.opcion.no)
                dbSQL.transaccionTermina()
            End If

        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargarDeBaseDeDatosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CargarDeBaseDeDatosToolStripMenuItem.Click
        Try
            If dbSQL.fncRegistroExiste("usu_id", "remote_desktop", "usu_id = " & G_USER_ID) Then
                'Escribimos el archivo
                Dim sfdXML As New SaveFileDialog
                Dim varXML As String = String.Empty

                varXML = String.Format("<?xml version=""1.0""?>{0}", vbCrLf)
                varXML = dbSQL.fncRetornaValor("SELECT rd_xml FROM remote_desktop WHERE usu_id = " & G_USER_ID)

                sfdXML.FileName = "RDPTI.XML"
                sfdXML.Filter = "Archivos XML (*.XML)|*.xml"
                Dim writer As New System.IO.StringWriter()
                If sfdXML.ShowDialog = DialogResult.OK Then
                    My.Computer.FileSystem.WriteAllText(sfdXML.FileName, varXML, False)
                    G_FILE_RDP_XML = sfdXML.FileName
                    oRDP.CargatreeView(tvRemotes, G_FILE_RDP_XML)
                    tvRemotes.ExpandAll()
                End If

            Else
                'Alertamos
                dbSQL.Mensaje("No tiene ningun dato almacenado en la base de datos", clSQL.opcion.no)
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub PantallaPrincipalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PantallaPrincipalToolStripMenuItem.Click
        MDI.Show()
        execCargaWorkGroup()
        MDI.BringToFront()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If ToolStripButton1.Tag Is Nothing Then
            SplitContainer2.SplitterDistance = SplitContainer1.Panel1.Height - ToolStrip2.Height
            ToolStripButton1.Tag = 1
            ToolStripButton1.Image = My.Resources.Plus

            ToolStripButton2.Image = My.Resources.Minus
            ToolStripButton2.Tag = Nothing
        Else
            SplitContainer2.SplitterDistance = (SplitContainer1.Panel1.Height / 2)
            ToolStripButton1.Tag = Nothing
            ToolStripButton1.Image = My.Resources.Minus
            ToolStripButton2.Image = My.Resources.Minus
            ToolStripButton2.Tag = Nothing
        End If

        If ToolStripButton1.Tag = 1 And ToolStripButton2.Tag = 0 Then
            SplitContainer2.IsSplitterFixed = True
        Else
            SplitContainer2.IsSplitterFixed = False
        End If

    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        If ToolStripButton2.Tag Is Nothing Then
            SplitContainer2.SplitterDistance = ToolStrip1.Height
            ToolStripButton2.Tag = 1
            ToolStripButton2.Image = My.Resources.Plus

            ToolStripButton1.Image = My.Resources.Minus
            ToolStripButton1.Tag = Nothing
        Else
            SplitContainer2.SplitterDistance = (SplitContainer1.Panel1.Height / 2)
            ToolStripButton2.Tag = Nothing
            ToolStripButton2.Image = My.Resources.Minus
            ToolStripButton1.Image = My.Resources.Minus
            ToolStripButton1.Tag = Nothing
        End If

        If ToolStripButton1.Tag = 0 And ToolStripButton2.Tag = 1 Then
            SplitContainer2.IsSplitterFixed = True
        Else
            SplitContainer2.IsSplitterFixed = False
        End If

    End Sub

#End Region

#Region "Nodos Temporales"
    ''' <summary>
    ''' Funcion para agregar Servidores desde el administrador
    ''' </summary>
    ''' <param name="_ID"></param>
    ''' <param name="_Name"></param>
    ''' <param name="_IP"></param>
    ''' <param name="_Usuario"></param>
    ''' <param name="_Password"></param>
    ''' <param name="_Linux"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AddServerTmp(ByVal _ID As Integer, ByVal _Name As String, ByVal _IP As String, ByVal _Usuario As String, ByVal _Password As String, ByVal _Linux As Boolean) As Boolean
        Try
            Dim n As TreeNode
            _NodeExistFlag = False

            For Each n In tvRemotes.Nodes
                PrintRecursive(n, _Name)
                If _NodeExistFlag Then
                    tvRemotes.SelectedNode = n
                    Me.BringToFront()
                End If
            Next

            For Each n In tvRemotestmp.Nodes
                PrintRecursive(n, _Name)
                If _NodeExistFlag Then
                    tvRemotestmp.SelectedNode = n
                    Me.BringToFront()
                End If
            Next


            'Agregamos el nodo al treeview
            If Not _NodeExistFlag Then
                'Agregamos el nodo al XML
                oRDP.ID = _ID
                oRDP.Nombre = _Name
                oRDP.IP = _IP
                oRDP.User = _Usuario
                oRDP.Password = _Password
                oRDP.Parent = ""
                oRDP.Linux = _Linux
                oRDP.Container = False
                oRDP.InsertarServer(G_FILE_RDP_TEMP_XML)
                tvRemotestmp.Nodes.Add(_ID.ToString, _Name, RDP_STAT_DISCONECT, RDP_STAT_DISCONECT).Tag = "1"
                'cambimos los controles
                If ToolStripButton1.Tag = 1 Then
                    SplitContainer2.SplitterDistance = (SplitContainer1.Panel1.Height / 2)
                    ToolStripButton1.Tag = Nothing
                    ToolStripButton1.Image = My.Resources.Minus
                    ToolStripButton2.Image = My.Resources.Minus
                    ToolStripButton2.Tag = Nothing
                    Me.BringToFront()
                End If
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Private Sub CreateFileXmlTmp()
        Try
            oRDP.GrabaXML(G_FILE_RDP_TEMP_XML, True)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    Private Sub tvRemotestmp_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles tvRemotestmp.MouseDoubleClick
        'Al momento de dar un doble clic coenctamos el nodo seleccionado
        _NodeName = tvRemotestmp.SelectedNode.Name
        srvConectarServer(G_FILE_RDP_TEMP_XML)
    End Sub

    Private Sub PrintRecursivetmp(ByVal n As TreeNode, ByVal _Name As String)
        Try
            System.Diagnostics.Debug.WriteLine(n.Text)
            If n.Text = _Name Then
                _NodeExistFlag = True
                tvRemotestmp.SelectedNode = n
                Me.BringToFront()
                Exit Sub
            End If

            Dim aNode As TreeNode
            For Each aNode In n.Nodes
                PrintRecursivetmp(aNode, _Name)
            Next
        Catch ex As Exception
            _NodeExistFlag = True
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub tvRemotestmp_MouseUp(sender As Object, e As MouseEventArgs) Handles tvRemotestmp.MouseUp
        If e.Button = System.Windows.Forms.MouseButtons.Right Then
            Dim _Point As Point = New Point(e.X, e.Y)
            Dim _Nodo As TreeNode = tvRemotestmp.GetNodeAt(_Point)
            If Not IsNothing(_Nodo) Then
                _NodeName = _Nodo.Name

                tvRemotestmp.SelectedNode = _Nodo
                GeneraMenuServerTmp()
                _MenuServerTmp.Show(tvRemotestmp, _Point)

            End If
        End If
    End Sub

    Private Sub GeneraMenuServerTmp()
        _MenuServerTmp = New ContextMenuStrip
        'Menu para conectar al servidor
        Dim _conectarServer As New ToolStripMenuItem("Conectar")
        AddHandler _conectarServer.Click, AddressOf srvConectarTmp
        _MenuServerTmp.Items.Add(_conectarServer)
        'Menu para desconectar del servidor
        Dim _Desconectar As New ToolStripMenuItem("Desconectar")
        AddHandler _Desconectar.Click, AddressOf srvDesconectarServer
        _MenuServerTmp.Items.Add(_Desconectar)
        'Menu para Ajustar la pantalla
        Dim _AjustaPantalla As New ToolStripMenuItem("Ajustar Pantalla")
        AddHandler _AjustaPantalla.Click, AddressOf srvAjustaPantalla
        _MenuServerTmp.Items.Add(_AjustaPantalla)
        'Menu para Pantalla completa
        Dim _PantallaCompleta As New ToolStripMenuItem("Pantalla Completa")
        AddHandler _PantallaCompleta.Click, AddressOf srvPantallaCompleta
        _MenuServerTmp.Items.Add(_PantallaCompleta)
        'Menu para eliminar el servidor del arbol
        'Dim _UnDockServer As New ToolStripMenuItem("Desacoplar")
        'AddHandler _UnDockServer.Click, AddressOf srvUnDockTmp
        '_MenuServerTmp.Items.Add(_UnDockServer)
        'Menu para eliminar el servidor del arbol
        Dim _eliminarServer As New ToolStripMenuItem("Quitar Servidor")
        AddHandler _eliminarServer.Click, AddressOf srvEliminaServidorTmp
        _MenuServerTmp.Items.Add(_eliminarServer)

    End Sub

    Private Sub srvConectarTmp()
        Try
            srvConectarServerTmp(G_FILE_RDP_TEMP_XML)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Conectar a un servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvConectarServerTmp(ByVal _File As String)
        Try
            oRDP.BuscaID(_NodeName, _File)
            'validamos si el nodo es windows o linux
            If Not SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then
                If Not oRDP.Linux Then
                    'Si es windows 
                    NuevoRDP(oRDP.ID, oRDP.Nombre, oRDP.IP, oRDP.User, dbEncrypt.Decrypt(oRDP.Password))
                Else
                    NuevaConsola(oRDP.ID, oRDP.IP, oRDP.User, dbEncrypt.Decrypt(oRDP.Password))
                End If
            Else
                CType(SplitContainer1.Panel2.Controls(_NodeName), Control).BringToFront()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para eliminar el servidor del arbol
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvEliminaServidorTmp()
        Try
            If tvRemotestmp.SelectedNode IsNot Nothing Then
                If tvRemotestmp.SelectedNode.Tag = 1 Then
                    'Revisamos si existe el control en el container
                    If SplitContainer1.Panel2.Controls.ContainsKey(_NodeName) Then


                        If SplitContainer1.Panel2.Controls(_NodeName).GetType = GetType(AxMSTSCLib.AxMsRdpClient9NotSafeForScripting) Then
                            If DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Connected.ToString() = "1" Then
                                DirectCast(SplitContainer1.Panel2.Controls(_NodeName), AxMSTSCLib.AxMsRdpClient9NotSafeForScripting).Disconnect()
                            End If
                            SplitContainer1.Panel2.Controls.RemoveByKey(_NodeName)
                        Else

                            'For x As Integer = 0 To _Ssh.Count - 1
                            '    If _Ssh(x).LocalEndPoint.ToString = DirectCast(SplitContainer1.Panel2.Controls(_NodeName), TerminalControl).Tag Then
                            '        _Ssh(x).Disconnect()
                            '        _Ssh.RemoveAt(x)
                            '        DirectCast(SplitContainer1.Panel2.Controls(_NodeName), TerminalControl).Unbind()
                            '        SplitContainer1.Panel2.Controls.RemoveByKey(_NodeName)
                            '        Exit For
                            '    End If
                            'Next
                        End If
                    End If

                    'Removemos el nodo
                    oRDP.ID = tvRemotestmp.SelectedNode.Name
                    oRDP.EliminarServer(G_FILE_RDP_TEMP_XML)
                    tvRemotestmp.SelectedNode.Remove()

                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' metodo para desacoplar el control a una nueva ventana
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvUnDockTmp()
        Try

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


#End Region

    ''' <summary>
    ''' Metodo para mostrar el control perteneciente al nodo
    ''' </summary>
    ''' <param name="_Name">ID del Server</param>
    ''' <param name="_Tag">Identificador si es grupo o nodo</param>
    ''' <param name="_Temp">Es temporal</param>
    Private Sub execMuestraControl(ByVal _Name As String, ByVal _Tag As String, Optional _Temp As Boolean = False)
        Try
            'Validamos el clic del usuario, si existe el control lo mostramos, de lo contrario mostramos un label con la informacion del nodo
            Dim _File As String = G_FILE_RDP_XML

            If _Temp Then
                _File = G_FILE_RDP_TEMP_XML
            End If

            If SplitContainer1.Panel2.Controls.ContainsKey(_Name) Then
                SplitContainer1.Panel2.Controls(_Name).BringToFront()
                oRDP.BuscaID(_Name, _File)
                Me.Text = String.Format("{0} ({1})", oRDP.Nombre, oRDP.IP)
            Else
                If _Tag = 1 Then
                    oRDP.BuscaID(_Name, _File)
                    lblMessage.Text = String.Format("Desconectado de {0} ({1})", oRDP.Nombre, oRDP.IP)
                    Me.Text = String.Format("{0} ({1})", oRDP.Nombre, oRDP.IP)
                    lblMessage.BringToFront()
                Else
                    lblMessage.Text = String.Format("Grupo {0}", _Name)
                    Me.Text = String.Format("Grupo {0}", _Name)
                    lblMessage.BringToFront()
                End If
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub TestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TestToolStripMenuItem.Click
        For Each _node As TreeNode In tvRemotes.Nodes
            MsgBox(_node.Name & " " & _node.Text)
            MsgBox(tvRemotes.Nodes.ContainsKey(_node.Name))
            MsgBox(tvRemotes.Nodes.ContainsKey(_node.Text))
        Next
    End Sub

    Private Sub tvRemotes_BeforeSelect(sender As Object, e As TreeViewCancelEventArgs) Handles tvRemotes.BeforeSelect
        execMuestraControl(e.Node.Name, e.Node.Tag)
    End Sub

    Private Sub tvRemotestmp_BeforeSelect(sender As Object, e As TreeViewCancelEventArgs) Handles tvRemotestmp.BeforeSelect
        execMuestraControl(e.Node.Name, e.Node.Tag, True)
    End Sub

    Private Sub tvRemotes_NodeMouseClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles tvRemotes.NodeMouseClick
        execMuestraControl(e.Node.Name, e.Node.Tag)
    End Sub

    Private Sub tvRemotestmp_NodeMouseClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles tvRemotestmp.NodeMouseClick
        execMuestraControl(e.Node.Name, e.Node.Tag, True)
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
End Class
