Imports System.Net
Imports System.Security.Cryptography.X509Certificates
Imports Telerik.WinControls

Public Class FrmCertAdd
    Private _Edit As Boolean = False
    Private _DateBegin As String = String.Empty
    Private _DateEnd As String = String.Empty
    Private _Url As String = String.Empty
    Private _Type As Integer
    Private _ServerID As String = 0

    Public Property Edit As Boolean
        Get
            Return _Edit
        End Get
        Set(value As Boolean)
            _Edit = value
        End Set
    End Property

    Public Property dateBegin As String
        Get
            Return _DateBegin
        End Get
        Set(value As String)
            _DateBegin = value
        End Set
    End Property

    Public Property dateEnd As String
        Get
            Return _DateEnd
        End Get
        Set(value As String)
            _DateEnd = value
        End Set
    End Property

    Public Property Type As Integer
        Get
            Return _Type
        End Get
        Set(value As Integer)
            _Type = value
        End Set
    End Property

    Public Property URL As String
        Get
            Return _Url
        End Get
        Set(value As String)
            _Url = value
        End Set
    End Property

    Public Property SERVERID As String
        Get
            Return _ServerID
        End Get
        Set(value As String)
            _ServerID = value
        End Set
    End Property

    Private Sub btnCargaInfo_Click(sender As Object, e As EventArgs) Handles btnCargaInfo.Click
        cargaInfoCert()
    End Sub

    Private Sub cargaInfoCert(Optional _proxy As String = "", Optional _USer As String = "", Optional _Pass As String = "")
        Try

            If txtURL.Text.Length > 0 Then

                Dim request As HttpWebRequest = WebRequest.Create(txtURL.Text)

                If _proxy.Length > 0 Then
                    Dim myProxy As New WebProxy()
                    myProxy.Address = New Uri(_proxy)
                    myProxy.Credentials = New NetworkCredential(_USer, _Pass)
                    request.Proxy = myProxy
                End If

                request.MaximumAutomaticRedirections = 100
                request.AllowAutoRedirect = True

                Dim response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)
                response.Close()

                Dim Cert As X509Certificate2 = New X509Certificate2(request.ServicePoint.Certificate)



                'txtURL.Text = Cert.GetNameInfo(X509NameType.SimpleName, False)
                dtCreate.Value = CDate(Cert.NotBefore.ToString)
                dtEnd.Value = CDate(Cert.NotAfter.ToString)
                cmdTypeCert.Text = Cert.SignatureAlgorithm.FriendlyName


            End If
        Catch ex As Exception
            If ex.Message.ToString.Contains("407") Then
                Dim Proxy As New FrmProxy
                Proxy.ShowDialog(Me)
                If Not Proxy.Cancel Then
                    cargaInfoCert(Proxy.Proxy, Proxy.USer, Proxy.Pass)
                Else
                    Exit Sub
                End If
            Else
                dbSQL.Mensaje(ex)
            End If
        End Try
    End Sub



    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub btnServer_Click(sender As Object, e As EventArgs) Handles btnServer.Click
        Dim _FrmAddServerProv As New FrmAddServerProv
        _FrmAddServerProv.LoadInfo = True
        _FrmAddServerProv.ShowDialog(Me)
        ClearMemory()
    End Sub

    Public Sub AddServer(ByVal _ID As String, ByVal _Name As String, ByVal _IP As String, ByVal _Nat As String)
        Try
            Dim _Existe As Boolean = False

            For Each _Row As Telerik.WinControls.UI.GridViewRowInfo In dtgDetalle.Rows
                If _Row.Cells(0).Value = _ID Then
                    _Existe = True
                End If
            Next

            If Not _Existe Then
                dtgDetalle.Rows.Add(_ID, _Name, _IP, _Nat)
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If txtURL.Text.Length > 0 And cmdTypeCert.Text.Length > 0 Then
            If Not _Edit Then
                execGrabaDatos()
            Else
                execActualizaDatos()
            End If

        Else
                lblError.Text = "Complete todos los campos"
        End If

    End Sub

    Private Sub execActualizaDatos()
        Try
            Dim _SQL As String

            _SQL = String.Format("Cert_url = '{0}', ", txtURL.Text)
            _SQL &= String.Format("catd_id = '{0}', ", cmdTypeCert.SelectedValue)
            _SQL &= String.Format("cert_datecreate = '{0}', ", dtCreate.Value)
            _SQL &= String.Format("cert_dateexpired = '{0}' ", dtEnd.Value)

            'dbSQL.fncUpdate("certificate", _SQL, )

        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub FrmCertAdd_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dtgDetalle.CurrentRow.Index >= 0 Then
            dtgDetalle.Rows.Remove(dtgDetalle.CurrentRow)
        End If
    End Sub

    Private Sub FrmCertAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargaTipoCertificado()

        '-------------Esta seccion es para ocultar las opciones del servidor

        btnOk.Location = New Point(89, 129)
        btnServer.Visible = False
        btnDelete.Visible = False
        btnCancel.Location = New Point(208, 129)
        RadGroupBox1.Size = New Size(377, 174)
        Me.Size = New Size(417, 250)

        '-------------------------------------------------------------------

        If _Edit Then
            txtURL.Text = _Url
            dtCreate.Value = CDate(_DateBegin)
            dtEnd.Value = CDate(_DateEnd)
            cmdTypeCert.SelectedValue = _Type
        End If

    End Sub

    Private Sub CargaTipoCertificado()
        Try

            'El ID del catalogo del tipo de Certificados en el 1
            cmdTypeCert.DataSource = dbSQL.fncSelect("exec sp_catalog_detail 1")
            cmdTypeCert.DisplayMember = "catd_value"
            cmdTypeCert.ValueMember = "catd_id"
            cmdTypeCert.SelectedIndex = -1

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execGrabaDatos()
        Try
            Dim _varIdentityCert As Integer = 0

            'se revisa si existe el tipo de certificado
            Dim _TypeCert As String = String.Empty
            Dim _CertTypeID As Integer = 0
            If Not cmdTypeCert.SelectedIndex >= 0 Then
                _TypeCert = dbSQL.fncRetornaValor(String.Format("SELECT catd_id FROM catalog_detail WHERE catd_value = '{0}'", cmdTypeCert.Text))
            End If

            dbSQL.transaccionInicia()

            'Si el tipo de certificado no existe lo creamos
            If _TypeCert.Length = 0 Then
                dbSQL.fncInsert("catalog_detail", "cat_id, catd_value", "1, '" & cmdTypeCert.Text & "'", clSQL.opcion.no)
                _CertTypeID = dbSQL.fncRetornaScopIdentity
            Else
                _CertTypeID = _TypeCert
            End If

            'Ingresamos los valores del certificado a la tabla certificate
            Dim _VarValues As String = String.Empty
            _VarValues = String.Format("'{0}' , ", txtURL.Text)
            _VarValues &= String.Format("'{0}' , ", _CertTypeID)
            _VarValues &= String.Format("'{0}', ", dtCreate.Text)
            _VarValues &= String.Format("'{0}' ", dtEnd.Text)

            dbSQL.fncInsert("certificate", "cert_url, catd_id, cert_datecreate, cert_dateexpired", _VarValues, clSQL.opcion.no)

            _varIdentityCert = dbSQL.fncRetornaScopIdentity

            'Enlazamos los certificados a los servidores indicados en el gridview

            'Esta parte aun no esta desarrollada

            dbSQL.transaccionTermina()

            Me.Close()
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

End Class
