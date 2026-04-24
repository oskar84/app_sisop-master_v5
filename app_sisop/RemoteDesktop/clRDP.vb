Imports System.Xml
Imports System.Xml.XPath
Imports System.IO

Public Class clRDP
    'Private _TreeView As New TreeView

    Private _IDServer As Integer = 0
    Private _NombreServer As String = String.Empty
    Private _IDNetwork As Integer = 0
    Private _IP As String = String.Empty
    Private _NAt As String = String.Empty
    Private _IDAccount As Integer = 0
    Private _User As String = String.Empty
    Private _Password As String = String.Empty
    Private _Domain As String = String.Empty
    Private _Linux As Boolean = False
    Private _Parent As String = String.Empty
    Private _Container As Boolean = False

    Public Sub New()
        'Creamos la tabla en Memoria
    End Sub

#Region "Propiedades de la clase"

    Public Property ID As Integer
        Get
            Return _IDServer
        End Get
        Set(value As Integer)
            _IDServer = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _NombreServer
        End Get
        Set(value As String)
            _NombreServer = value
        End Set
    End Property

    Public Property Network As Integer
        Get
            Return _IDNetwork
        End Get
        Set(value As Integer)
            _IDNetwork = value
        End Set
    End Property

    Public Property IP As String
        Get
            Return _IP
        End Get
        Set(value As String)
            _IP = value
        End Set
    End Property

    Public Property NAT As String
        Get
            Return _NAt
        End Get
        Set(value As String)
            _NAt = value
        End Set
    End Property

    Public Property Account As Integer
        Get
            Return _IDNetwork
        End Get
        Set(value As Integer)
            _IDNetwork = value
        End Set
    End Property

    Public Property User As String
        Get
            Return _User
        End Get
        Set(value As String)
            _User = value
        End Set
    End Property

    Public Property Password As String
        Get
            Return _Password
        End Get
        Set(value As String)
            _Password = value
        End Set
    End Property

    Public Property Domain As String
        Get
            Return _Domain
        End Get
        Set(value As String)
            _Domain = value
        End Set
    End Property

    Public Property Linux As Boolean
        Get
            Return _Linux
        End Get
        Set(value As Boolean)
            _Linux = value
        End Set
    End Property

    Public Property Parent As String
        Get
            Return _Parent
        End Get
        Set(value As String)
            _Parent = value
        End Set
    End Property

    Public Property Container As Boolean
        Get
            Return _Container
        End Get
        Set(value As Boolean)
            _Container = value
        End Set
    End Property

    Public Sub CargatreeView(ByRef _TreeView As TreeView, ByVal _File As String)
        Try
            If File.ReadAllLines(_File).Length > 0 Then
                Dim doc As New XPathDocument(_File)
                Dim nav As XPathNavigator = doc.CreateNavigator()
                Dim expr As XPathExpression
                Dim iterator As XPathNodeIterator
                Dim _nNode As TreeNode
                _TreeView.Nodes.Clear()

                ' Recorremos los servidores
                expr = nav.Compile("/RDP/Server")
                iterator = nav.[Select](expr)
                While iterator.MoveNext()
                    _nNode = New TreeNode
                    Dim nav2 As XPathNavigator = iterator.Current.Clone()

                    If nav2.SelectSingleNode("parent").Value.ToString.Length > 0 Then
                        If _TreeView.Nodes.ContainsKey(nav2.SelectSingleNode("parent").Value.ToString) Then
                            _TreeView.Nodes(nav2.SelectSingleNode("parent").Value).Nodes.Add(nav2.GetAttribute("srv_id", ""), nav2.SelectSingleNode("srv_name").Value, RDP_STAT_DISCONECT, RDP_STAT_DISCONECT).Tag = "1"
                            '_nNode.Name = nav2.GetAttribute("srv_id", "")
                            '_nNode.Text = nav2.SelectSingleNode("srv_name").Value
                            '_nNode.ImageKey = RDP_STAT_DISCONECT
                            '_nNode.SelectedImageKey = RDP_STAT_DISCONECT
                            '_TreeView.Nodes(nav2.SelectSingleNode("parent").Value).Nodes.Add(_nNode)
                        Else
                            'Este es padre
                            _TreeView.Nodes.Add(nav2.SelectSingleNode("parent").Value, nav2.SelectSingleNode("parent").Value, RDP_STAT_PARENT, RDP_STAT_PARENT).Tag = "0"
                            _TreeView.Nodes(nav2.SelectSingleNode("parent").Value).Nodes.Add(nav2.GetAttribute("srv_id", ""), nav2.SelectSingleNode("srv_name").Value, RDP_STAT_DISCONECT, RDP_STAT_DISCONECT).Tag = "1"
                        End If
                    Else
                        _TreeView.Nodes.Add(nav2.GetAttribute("srv_id", ""), nav2.SelectSingleNode("srv_name").Value, RDP_STAT_DISCONECT, RDP_STAT_DISCONECT).Tag = "1"
                    End If
                End While
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

#End Region

#Region "Metodos de la clase"
    'Metodos para Buscar/Insertar/Eliminar/Modifica
    ''' <summary>
    ''' Metodo para buscar un nodo en especifico
    ''' </summary>
    ''' <param name="_ID"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function existe(ByVal _ID As Integer) As Boolean
        Try
            Dim varReturn As Boolean = False

            'For Each _Row As DataRow In _DataTable.Rows
            '    If _Row.Item("srv_id") = _ID Then
            '        varReturn = True
            '        Exit For
            '    End If
            'Next

            Return varReturn
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Busca la informacion del nodo por ID [atributo]
    ''' </summary>
    ''' <param name="_ID"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function BuscaID(ByVal _ID As Integer, ByVal _File As String) As Boolean
        Try
            Dim doc As New XPathDocument(_File)
            Dim oldTitle As Integer
            Dim expr As XPathExpression
            Dim Iterator As XPathNodeIterator
            Dim nav As XPathNavigator

            nav = doc.CreateNavigator()
            If _ID > 0 Then
                oldTitle = _ID
                expr = nav.Compile((Convert.ToString("/RDP/Server[@srv_id='") & _ID) + "']")
                Iterator = nav.[Select](expr)

                If Iterator.MoveNext() Then
                    Dim nav2 As XPathNavigator = Iterator.Current.Clone()
                    _IDServer = CInt(nav2.GetAttribute("srv_id", ""))
                    _NombreServer = nav2.SelectSingleNode("srv_name").Value
                    _IP = nav2.SelectSingleNode("ip").Value
                    _User = nav2.SelectSingleNode("user").Value
                    _Password = nav2.SelectSingleNode("password").Value
                    _Linux = nav2.SelectSingleNode("linux").Value
                    _Container = CBool(nav2.SelectSingleNode("container").Value.ToString)
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function

    ''' <summary>
    ''' Busta el Nodo por nombre
    ''' </summary>
    ''' <param name="_Nombre"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function BuscaNombre(ByVal _Nombre As String, ByVal _File As String) As Boolean
        Try
            Dim doc As New XPathDocument(_File)
            Dim oldTitle As String
            Dim expr As XPathExpression
            Dim Iterator As XPathNodeIterator
            Dim nav As XPathNavigator

            nav = doc.CreateNavigator()
            If _Nombre.Length > 0 Then
                oldTitle = _Nombre
                expr = nav.Compile((Convert.ToString("/RDP/Server[srv_name='") & _Nombre) + "']")
                Iterator = nav.[Select](expr)

                If Iterator.MoveNext() Then
                    Dim nav2 As XPathNavigator = Iterator.Current.Clone()
                    _IDServer = CInt(nav2.GetAttribute("srv_id", ""))
                    _NombreServer = nav2.SelectSingleNode("srv_name").Value
                    _IP = nav2.SelectSingleNode("ip").Value
                    _NAt = nav2.SelectSingleNode("nat").Value
                    _User = nav2.SelectSingleNode("user").Value
                    _Domain = nav2.SelectSingleNode("domain").Value
                    _Password = nav2.SelectSingleNode("password").Value
                    _Linux = nav2.SelectSingleNode("linux").Value
                    _Container = CBool(nav2.SelectSingleNode("container").Value.ToString)
                End If
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Public Sub InsertarServer(ByVal _File As String)
        Try
            Dim reader As New XmlTextReader(_File)
            Dim doc As New XmlDocument()
            doc.Load(reader)
            reader.Close()
            Dim currNode As XmlNode

            Dim docFrag As XmlDocumentFragment = doc.CreateDocumentFragment()

            docFrag.InnerXml = "<Server srv_id=""" & _IDServer & """>" & vbCrLf &
                               "    <srv_name>" & _NombreServer & "</srv_name>" & vbCrLf &
                               "    <ip>" & _IP & "</ip>" & vbCrLf &
                               "    <user>" & _User & "</user>" & vbCrLf &
                               "    <password>" & _Password & "</password>" & vbCrLf &
                               "    <linux>" & _Linux & "</linux>" & vbCrLf &
                               "    <parent>" & _Parent & "</parent>" & vbCrLf &
                               "    <container>" & CInt(_Container) & "</container>" & vbCrLf &
                               "</Server>"

            currNode = doc.DocumentElement
            currNode.InsertAfter(docFrag, currNode.LastChild)
            doc.Save(_File)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Sub UpdateParent(ByVal _File As String)
        ' basically the same as remove node
        Try
            Dim reader As New XmlTextReader(_File)
            Dim doc As New XmlDocument()
            doc.Load(reader)
            reader.Close()

            'Select the cd node with the matching title
            Dim oldCd As XmlNode
            Dim root As XmlElement = doc.DocumentElement
            oldCd = root.SelectSingleNode("/RDP/Server[@srv_id='" & _IDServer & "']")
            oldCd.ChildNodes(5).InnerText = _Parent
            doc.Save(_File)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Function EliminarServer(ByVal _File As String) As Boolean
        Try
            Dim reader As New XmlTextReader(_File)
            Dim doc As New XmlDocument()
            doc.Load(reader)
            reader.Close()

            'Select the cd node with the matching title
            Dim cd As XmlNode
            Dim root As XmlElement = doc.DocumentElement
            cd = root.SelectSingleNode("/RDP/Server[@srv_id='" & _IDServer & "']")

            root.RemoveChild(cd)
            'save the output to a file 
            doc.Save(_File)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Function

    Public Function Actualizar() As Boolean

    End Function

    Public Function SetXMLFile() As String
        Try
            Dim ofdXML As New OpenFileDialog
            ofdXML.FileName = G_FILE_RDP_NAME_XML
            ofdXML.Filter = G_FILE_RDP_TYPE_XML
            'ofdXML.ShowDialog()
            If ofdXML.ShowDialog = DialogResult.OK Then
                Return ofdXML.FileName.ToString
            Else
                Return Nothing
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return Nothing
        End Try
    End Function

    Public Function GrabaXML(ByVal _File As String, Optional ByVal _tmp As Boolean = False) As Boolean
        Try

            Dim sfdXML As New SaveFileDialog
            Dim varXML As String = String.Empty

            varXML = String.Format("<?xml version=""1.0""?>{0}<RDP>{0}</RDP>", vbCrLf)

            sfdXML.FileName = G_FILE_RDP_NAME_XML
            sfdXML.Filter = G_FILE_RDP_TYPE_XML
            Dim writer As New System.IO.StringWriter()


            If Not _tmp Then
                If _File.Length = 0 Then
                    If sfdXML.ShowDialog = DialogResult.OK Then
                        My.Computer.FileSystem.WriteAllText(sfdXML.FileName, varXML, False)
                        _File = sfdXML.FileName
                        G_FILE_RDP_XML = _File
                    End If

                End If
            Else
                My.Computer.FileSystem.WriteAllText(_File, varXML, False)
                G_FILE_RDP_TEMP_XML = _File
            End If

            If _File.Length > 0 Then
                '_DataTable.WriteXml(_File, True)
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return False
        End Try
    End Function

#End Region

End Class
