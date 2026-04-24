Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Localization

Public Class FrmProvAccess
    Private _AccMenu As RadContextMenu
    Private _SrvMenu As RadContextMenu


    Private Sub GeneraAccMenu()
        Try
            _AccMenu = New RadContextMenu
            _AccMenu.ThemeName = "TelerikMetroBlue"
            Dim _menuPassword As New RadMenuItem("Deshabilitar")
            AddHandler _menuPassword.Click, AddressOf accDisable
            _menuPassword.Image = My.Resources.employee_man_lock16x16
            _AccMenu.Items.Add(_menuPassword)

            Dim _menuDesbloq As New RadMenuItem("Habilitar")
            AddHandler _menuDesbloq.Click, AddressOf accEnable
            _menuDesbloq.Image = My.Resources.employee_man_unlock16x16
            _AccMenu.Items.Add(_menuDesbloq)

            Dim _menuAddTime As New RadMenuItem("Agregar Tiempo")
            AddHandler _menuAddTime.Click, AddressOf srvAddTime
            _menuAddTime.Image = My.Resources.clock16x16
            _AccMenu.Items.Add(_menuAddTime)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub GeneraSrvMenu()
        Try
            _SrvMenu = New RadContextMenu
            _SrvMenu.ThemeName = "TelerikMetroBlue"

            Dim _menuPassword As New RadMenuItem("Deshabilitar")
            AddHandler _menuPassword.Click, AddressOf srvDisable
            _menuPassword.Image = My.Resources.computer_network_delete216x16
            _SrvMenu.Items.Add(_menuPassword)

            Dim _menuDesbloq As New RadMenuItem("Habilitar")
            AddHandler _menuDesbloq.Click, AddressOf srvEnable
            _menuDesbloq.Image = My.Resources.computer_network_ok216x16
            _SrvMenu.Items.Add(_menuDesbloq)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cambiar la fecha y hora final
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvAddTime()
        Try
            'Levantamos la pantalla para cambiar el tiempo de finalizacion
            Dim _frmAccessDateEnd As New FrmAccessDateEnd
            _frmAccessDateEnd.frmDateEnd = fncDate(dtgServerAcc.CurrentRow.Cells("pacc_date_end").Value)
            _frmAccessDateEnd.frmDateBegin = fncDate(dtgServerAcc.CurrentRow.Cells("pacc_date_start").Value)
            _frmAccessDateEnd.frmIDAccess = dtgServerAcc.CurrentRow.Cells("pacc_id").Value
            _frmAccessDateEnd.frmIDUser = dtgServerAcc.CurrentRow.Cells("usu_id").Value
            _frmAccessDateEnd.ShowDialog(Me)
            If _frmAccessDateEnd.frmFlagCargas Then
                execCargaEncabezado()
            End If
            _frmAccessDateEnd.Dispose()
            ClearMemory()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Inabilitar el acceso completo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub accDisable()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("pacc_stat = 0")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("provider_access", varSQL, String.Format("pacc_id = {0}", dtgServerAcc.CurrentRow.Cells("pacc_id").Value), dtgServerAcc.CurrentRow.Cells("pacc_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            execCargaEncabezado()
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Habilitar el Acceso completo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub accEnable()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("pacc_stat = 1")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("provider_access", varSQL, String.Format("pacc_id = {0}", dtgServerAcc.CurrentRow.Cells("pacc_id").Value), dtgServerAcc.CurrentRow.Cells("pacc_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            execCargaEncabezado()
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Desabilitar el acceso al servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvDisable()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("paccd_stat = 0")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("provider_access_det", varSQL, String.Format("paccd_id = {0}", dtgDetalle.CurrentRow.Cells("paccd_id").Value), dtgDetalle.CurrentRow.Cells("paccd_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            execCargaDetalle(dtgServerAcc.CurrentRow.Cells("pacc_id").Value)
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para Habilitar el Acceso al servidor
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub srvEnable()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("paccd_stat = 1")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("provider_access_det", varSQL, String.Format("paccd_id = {0}", dtgDetalle.CurrentRow.Cells("paccd_id").Value), dtgDetalle.CurrentRow.Cells("paccd_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            execCargaDetalle(dtgServerAcc.CurrentRow.Cells("pacc_id").Value)
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub FrmProvAccess_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        dtpDel.Value = Date.Now
        dtpAL.Value = Date.Now
        execCargaEncabezado()
        dtgServerAcc.EnableAlternatingRowColor = True
        dtgDetalle.EnableAlternatingRowColor = True
    End Sub


    ''' <summary>
    ''' Metodo para cargar los encabezados de los accesos del mes
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub execCargaEncabezado()
        Try
            Dim _DataTable As New DataTable
            Dim varSQL As String = String.Empty

            varSQL = "SELECT " & vbCrLf
            varSQL &= "		A.pacc_id, " & vbCrLf
            varSQL &= "		A.pacc_date, " & vbCrLf
            varSQL &= "		A.pacc_ambiente,  " & vbCrLf
            varSQL &= "		A.pacc_reason, " & vbCrLf
            varSQL &= "		A.usu_id, " & vbCrLf
            varSQL &= "		B.usu_name as usu_name_prov, " & vbCrLf
            varSQL &= "		A.pacc_stat, " & vbCrLf
            varSQL &= "		CASE A.pacc_stat " & vbCrLf
            varSQL &= "		WHEN 1 THEN 'Activo'" & vbCrLf
            varSQL &= "		WHEN 0 THEN 'Inactivo'" & vbCrLf
            varSQL &= "		END		as estado," & vbCrLf
            varSQL &= "		A.usu_id_asig, " & vbCrLf
            varSQL &= "		C.usu_name as usu_name, " & vbCrLf
            varSQL &= "		A.pacc_date_start, " & vbCrLf
            varSQL &= "		A.pacc_date_end " & vbCrLf
            varSQL &= "FROM " & vbCrLf
            varSQL &= "		provider_access A " & vbCrLf
            varSQL &= "	LEFT OUTER JOIN " & vbCrLf
            varSQL &= "		usuario B " & vbCrLf
            varSQL &= "	ON " & vbCrLf
            varSQL &= "		B.usu_id = A.usu_id " & vbCrLf
            varSQL &= "	LEFT OUTER JOIN " & vbCrLf
            varSQL &= "		usuario C " & vbCrLf
            varSQL &= "	ON " & vbCrLf
            varSQL &= "		C.usu_id = A.usu_id_asig " & vbCrLf
            varSQL &= "WHERE " & vbCrLf
            varSQL &= String.Format(" CAST(A.pacc_date AS DATE) BETWEEN '{0}' AND '{1}' {2}", dtpDel.Value.ToString("yyyy-MM-dd"), dtpAL.Value.ToString("yyyy-MM-dd"), vbCrLf)

            If txtMotivo.Text.Length > 0 Then
                varSQL &= String.Format("	AND A.pacc_reason LIKE '%{0}%' {1}", txtMotivo.Text, vbCrLf)
            End If

            If txtAmbiente.Visible Then
                If txtAmbiente.Text.Length > 0 Then
                    varSQL &= String.Format("	AND A.pacc_ambiente LIKE '%{0}%' {1}", txtAmbiente.Text, vbCrLf)
                End If
            End If

            If txtUser.Text.Length > 0 Then
                varSQL &= String.Format("	AND C.usu_name LIKE '%{0}%' {1}", txtUser.Text, vbCrLf)
            End If

            If txtProveedor.Text.Length > 0 Then
                varSQL &= String.Format("	AND B.usu_name LIKE '%{0}%' {1}", txtProveedor.Text, vbCrLf)
            End If
            varSQL &= " ORDER BY A.pacc_id DESC "
            _DataTable = dbSQL.fncSelect(varSQL)

            dtgServerAcc.DataSource = _DataTable

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        execCargaEncabezado()
    End Sub

    Private Sub RadDock1_AutoHideWindowDisplayed(sender As Object, e As UI.Docking.DockWindowEventArgs) Handles RadDock1.AutoHideWindowDisplayed
        If e.DockWindow.Name = "ToolWindow2" Then
            If dtgServerAcc.RowCount > 0 Then
                execCargaDetalle(dtgServerAcc.CurrentRow.Cells("pacc_id").Value)
            End If
        End If
    End Sub

    Private Sub dtgServerAcc_CommandCellClick(sender As Object, e As EventArgs) Handles dtgServerAcc.CommandCellClick
        Try
            'Dim _frmkeyloggerview As New FrmKeyLoggerView

            '_frmkeyloggerview.AccessId = dtgServerAcc.CurrentRow.Cells("pacc_id").Value
            '_frmkeyloggerview.AccessMotivo = dtgServerAcc.CurrentRow.Cells("pacc_reason").Value
            '_frmkeyloggerview.AccessProveedor = dtgServerAcc.CurrentRow.Cells("usu_name_prov").Value
            '_frmkeyloggerview.AccessUser = dtgServerAcc.CurrentRow.Cells("usu_name").Value
            '_frmkeyloggerview.AccessState = dtgServerAcc.CurrentRow.Cells("pacc_stat").Value
            '_frmkeyloggerview.AccessDateEnd = dtgServerAcc.CurrentRow.Cells("pacc_date_start").Value
            '_frmkeyloggerview.AccessDateStart = dtgServerAcc.CurrentRow.Cells("pacc_date_end").Value
            '_frmkeyloggerview.Show()

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub dtgServerAcc_ContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs) Handles dtgServerAcc.ContextMenuOpening
        If dtgServerAcc.CurrentRow.Index >= 0 Then
            GeneraAccMenu()
            e.ContextMenu = _AccMenu.DropDown
        End If
    End Sub

    Private Sub dtgServerAcc_CurrentRowChanged(sender As Object, e As UI.CurrentRowChangedEventArgs) Handles dtgServerAcc.CurrentRowChanged
        Try
            If ToolWindow2.DockState = UI.Docking.DockState.Docked Then
                execCargaDetalle(dtgServerAcc.CurrentRow.Cells("pacc_id").Value)
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para cargar el Detalle de los acceso
    ''' </summary>
    ''' <param name="_IDPAccess"></param>
    ''' <remarks></remarks>
    Private Sub execCargaDetalle(ByVal _IDPAccess As Integer)
        Try
            Dim varSQL As String = String.Empty
            Dim _DataTableDetalle As New DataTable

            varSQL &= "SELECT "
            varSQL &= "		A.paccd_id, "
            varSQL &= "		A.paccd_stat, "
            varSQL &= "		CASE A.paccd_stat "
            varSQL &= "		WHEN 1 THEN 'Activo' "
            varSQL &= "		WHEN 0 THEN 'Inactivo' "
            varSQL &= "		END			AS status, "
            varSQL &= "		A.paccd_date, "
            varSQL &= "		A.srv_id, "
            varSQL &= "		B.srv_name, "
            varSQL &= "		B.srv_hostname, "
            varSQL &= "		B.srv_desc, "
            varSQL &= "		A.acc_id, "
            varSQL &= "		C.acc_name, "
            varSQL &= "		C.acc_domain, "
            varSQL &= "		A.net_id, "
            varSQL &= "		D.net_ip, "
            varSQL &= "		D.net_nat, "
            varSQL &= "		A.pacc_id "
            varSQL &= "FROM "
            varSQL &= "		provider_access_det A "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		server B "
            varSQL &= "	ON"
            varSQL &= "		A.srv_id = B.srv_id "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		account C "
            varSQL &= "	ON "
            varSQL &= "		A.acc_id = C.acc_id "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		network D "
            varSQL &= "	ON "
            varSQL &= "		A.net_id = D.net_id "
            varSQL &= "WHERE "
            varSQL &= String.Format("		pacc_id = {0} ", _IDPAccess)

            _DataTableDetalle = dbSQL.fncSelect(varSQL)
            dtgDetalle.DataSource = _DataTableDetalle

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnClean_Click(sender As Object, e As EventArgs) Handles btnClean.Click
        txtAmbiente.Text = ""
        txtMotivo.Text = ""
        txtProveedor.Text = ""
        txtUser.Text = ""
        execCargaEncabezado()
    End Sub

    Private Sub dtgDetalle_ContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs) Handles dtgDetalle.ContextMenuOpening
        If dtgDetalle.CurrentRow.Index >= 0 Then
            GeneraSrvMenu()
            e.ContextMenu = _SrvMenu.DropDown
        End If
    End Sub

    Private Sub btnAddServer_Click(sender As Object, e As EventArgs) Handles btnAddServer.Click
        Dim _FrmAddServerProv As New FrmAddServerProv
        _FrmAddServerProv.IdAccess = dtgServerAcc.CurrentRow.Cells("pacc_id").Value
        _FrmAddServerProv.ShowDialog(Me)
        _FrmAddServerProv.Dispose()
        execCargaDetalle(dtgServerAcc.CurrentRow.Cells("pacc_id").Value)
        ClearMemory()
    End Sub
End Class
