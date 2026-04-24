Imports System.Net
Imports System.Security.Cryptography.X509Certificates
Imports Telerik.WinControls
Imports Telerik.WinControls.UI.Localization

Public Class frmCert

    Private Sub FrmCert_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Colocamos que el lenguaje es en español
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        CargaCertificados()
        CargaTipoCertificado()

        'Se carga el primer dia del mes
        dtpInicio.Value = New DateTime(Year(Date.Now), Month(Date.Now), 1)
        'Se carga el ultimo dia del mes
        dtpFinal.Value = New DateTime(Year(Date.Now), Month(Date.Now), DateTime.DaysInMonth(Year(Date.Now), Month(Date.Now)))

    End Sub



    Private Sub CargaCertificados(Optional ByVal _Filtra As Boolean = False)
        Try
            Dim _DataTable As New DataTable
            Dim _VarQuery As String = String.Empty

            _VarQuery &= "SELECT "
            _VarQuery &= "		A.cert_id, "
            _VarQuery &= "		A.cert_url, "
            _VarQuery &= "		A.catd_id, "
            _VarQuery &= "		A.cert_datecreate, "
            _VarQuery &= "		A.cert_dateexpired, "
            _VarQuery &= "		B.catd_value "
            _VarQuery &= "FROM "
            _VarQuery &= "		certificate A "
            _VarQuery &= "	LEFT OUTER JOIN "
            _VarQuery &= "		catalog_detail B "
            _VarQuery &= "	ON "
            _VarQuery &= "		B.catd_id = A.catd_id "
            _VarQuery &= "		WHERE 1 = 1 "

            If _Filtra Then
                If txtURL.Text.Length > 0 Then
                    _VarQuery &= "	AND	A.cert_url LIKE '%" & txtURL.Text & "%' "
                End If

                If cmbTypeCert.SelectedIndex >= 0 Then
                    _VarQuery &= "	AND	A.catd_id LIKE '%" & cmbTypeCert.SelectedValue & "%' "
                End If

                If dtpFinal.Value >= dtpInicio.Value Then
                    _VarQuery &= String.Format(" AND A.cert_datecreate BETWEEN '{0} 00:00:00.000'	AND  '{1} 00:00:00.000' ", dtpInicio.Value.ToString("dd/MM/yyyy"), dtpFinal.Value.ToString("dd/MM/yyyy"))
                    _VarQuery &= String.Format(" AND A.cert_dateexpired BETWEEN '{0} 00:00:00.000'	AND  '{1} 00:00:00.000' ", dtpInicio.Value.ToString("dd/MM/yyyy"), dtpFinal.Value.ToString("dd/MM/yyyy"))
                End If
            End If

            _DataTable = dbSQL.fncSelect(_VarQuery)

            dtgCertificate.DataSource = _DataTable

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaTipoCertificado()
        Try

            'El ID del catalogo del tipo de Certificados en el 1
            cmbTypeCert.DataSource = dbSQL.fncSelect("exec sp_catalog_detail 1")
            cmbTypeCert.DisplayMember = "catd_value"
            cmbTypeCert.ValueMember = "catd_id"
            cmbTypeCert.SelectedIndex = -1

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnAddCert_Click(sender As Object, e As EventArgs) Handles btnAddCert.Click
        Dim _FrmCertAdd As New FrmCertAdd
        _FrmCertAdd.ShowDialog(Me)
        CargaCertificados()
    End Sub

    Private Sub FrmCert_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub dtgCertificate_CommandCellClick(sender As Object, e As EventArgs) Handles dtgCertificate.CommandCellClick
        'Accion para mostrar el password dentro del datagrid
        If dtgCertificate.CurrentColumn.Name = "btnActualizar" Then

            Dim _ID As Integer = dtgCertificate.CurrentRow.Cells(0).Value
            Dim _URl As String = dtgCertificate.CurrentRow.Cells(1).Value

            cargaInfoCert(_ID, _URl)
        End If
    End Sub


    Private Sub cargaInfoCert(Optional _ID As Integer = 0, Optional _url As String = "", Optional _proxy As String = "", Optional _USer As String = "", Optional _Pass As String = "")
        Try

            Dim request As HttpWebRequest = WebRequest.Create(_url)

            If _proxy.Length > 0 Then
                Dim myProxy As New WebProxy()
                myProxy.Address = New Uri(_proxy)
                myProxy.Credentials = New NetworkCredential(_USer, _Pass)
                request.Proxy = myProxy
            End If

            request.MaximumAutomaticRedirections = 100
            request.AllowAutoRedirect = False

            Dim response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)
            response.Close()

            Dim Cert As X509Certificate2 = New X509Certificate2(request.ServicePoint.Certificate)

            Try
                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("certificate", "cert_datecreate = '" & Cert.NotBefore.ToString("dd/MM/yyyy HH:mm:ss") & "', cert_dateexpired = '" & Cert.NotAfter.ToString("dd/MM/yyyy HH:mm:ss") & "'", "cert_url = '" & _url & "'", _ID, clSQL.opcion.no)
                dbSQL.transaccionTermina()
            Catch ex As Exception
                dbSQL.transaccionCancela()
            End Try

            CargaCertificados()
        Catch ex As Exception
            If ex.Message.ToString.Contains("407") Then
                Dim Proxy As New FrmProxy
                Proxy.ShowDialog(Me)
                If Not Proxy.Cancel Then
                    cargaInfoCert(_ID, _url, Proxy.Proxy, Proxy.USer, Proxy.Pass)
                Else
                    Exit Sub
                End If
            Else
                dbSQL.Mensaje(ex)
            End If
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Try

            CargaCertificados(True)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnClean_Click(sender As Object, e As EventArgs) Handles btnClean.Click
        Try

            txtURL.Text = String.Empty
            cmbTypeCert.SelectedIndex = -1
            dtpFinal.Value = Date.Now
            dtpInicio.Value = Date.Now

            CargaCertificados()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnDeleteCert_Click(sender As Object, e As EventArgs) Handles btnDeleteCert.Click
        Try
            'Eliminamos el Certificado
            RadMessageBox.SetThemeName(G_THEME_NAME)
            Dim ds As DialogResult = RadMessageBox.Show(Me, "Esta seguro de eliminar este Certificado?", "Elimar Certificado", MessageBoxButtons.YesNo, RadMessageIcon.Question)
            If ds = System.Windows.Forms.DialogResult.Yes Then
                Dim _Row As Integer = dtgCertificate.Rows(dtgCertificate.CurrentRow.Index).Cells(0).Value

                dbSQL.transaccionInicia()

                dbSQL.fncDelete("certificate", "cert_id = " & _Row, clSQL.opcion.no)

                dbSQL.transaccionTermina()
                CargaCertificados()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnEditCert_Click(sender As Object, e As EventArgs) Handles btnEditCert.Click
        Try
            Dim _frmCertAdd As New FrmCertAdd
            _frmCertAdd.Edit = True

            _frmCertAdd.SERVERID = dtgCertificate.Rows(dtgCertificate.CurrentCell.RowIndex).Cells("cert_id").Value.ToString
            _frmCertAdd.URL = dtgCertificate.Rows(dtgCertificate.CurrentCell.RowIndex).Cells("cert_url").Value.ToString
            _frmCertAdd.Type = dtgCertificate.Rows(dtgCertificate.CurrentCell.RowIndex).Cells("catd_id").Value.ToString
            _frmCertAdd.dateBegin = dtgCertificate.Rows(dtgCertificate.CurrentCell.RowIndex).Cells("cert_datecreate").Value.ToString
            _frmCertAdd.dateEnd = dtgCertificate.Rows(dtgCertificate.CurrentCell.RowIndex).Cells("cert_dateexpired").Value.ToString
            _frmCertAdd.ShowDialog(Me)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class
