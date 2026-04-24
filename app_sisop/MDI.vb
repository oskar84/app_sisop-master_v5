Imports Telerik.WinControls
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports System.Threading
Imports System.Runtime.InteropServices


Public Class MDI

    Private Delegate Sub InvokeAccount()

#Region "Control de tiempo inactivo LostFocus"

    Private valueProgress As Integer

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

    Private Sub Timer1_Tick(sender As Object, e As EventArgs)
        Try
            CloseBasedOntime(startTime)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
    Public Sub CloseBasedOntime(ByVal startTime As DateTime)
        Try
            Dim spResult As TimeSpan = Now() - startTime

            If spResult.TotalSeconds >= (G_TIME_RESTART_APP * 60) Then
                G_FLAG_RESTART = 1
                Dim varFormOpen(CInt(Application.OpenForms.Count) - 1) As String
                Dim xCount As Integer = 0

                For i As Integer = System.Windows.Forms.Application.OpenForms.Count - 1 To 1 Step -1
                    Dim form As Form = System.Windows.Forms.Application.OpenForms(i)
                    form.Close()
                Next i

                Application.Restart()
            ElseIf spResult.TotalSeconds < (G_TIME_RESTART_APP * 60) Then
                If pgbIdle.Value1 < spResult.TotalSeconds Then
                    pgbIdle.Value1 = (spResult.TotalSeconds)
                End If
            Else
                pgbIdle.Value1 = 0
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
    Private Sub Form1_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Try
            TimerClose.Enabled = False
            pgbIdle.Value1 = 0
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
#End Region

    'Public Sub New()

    '    ' This call is required by the designer.
    '    InitializeComponent()

    '    ' Add any initialization after the InitializeComponent() call.
    '    ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    'End Sub

    Public Sub execCargaFormulario(ByVal frmhijo As Telerik.WinControls.UI.RadForm, ByVal frmpapa As Form)
        Dim cargado As Boolean = False

        For Each llamado As Telerik.WinControls.UI.RadForm In frmpapa.MdiChildren
            If llamado.Name = frmhijo.Name Then
                cargado = True
                llamado.Focus()
                Exit For
            End If
        Next

        If Not cargado Then
            frmhijo.MdiParent = frmpapa
            ThemeResolutionService.ApplyThemeToControlTree(frmhijo, G_THEME_NAME)
            frmhijo.Show()
        End If
    End Sub

    Private Sub MDI_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not _Reiniciar Then
            Application.Exit()
        End If
    End Sub

    Sub UpgradeMySetings()
        If Not My.Settings.MustUpgrade Then
            MsgBox("Actualiza Configuracion; " & My.Settings.MustUpgrade)
            My.Settings.Upgrade()
            My.Settings.MustUpgrade = True
            My.Settings.Save()
        End If
    End Sub

    ''' <summary>
    ''' Funcion para Ocultar los iconos cuando se encuentre en localDB
    ''' </summary>
    Private Sub execLocalDbAccess()
        Try
            'Pestaña de usuarios
            tbUser.Visibility = ElementVisibility.Collapsed
            'Pestana de SYNCDB
            RadRibbonBarGroup9.Visibility = ElementVisibility.Collapsed
            'Perstaña de Nuevo Server
            btnNuevoServer.Visibility = ElementVisibility.Collapsed
            'Pestaña de Inventarios
            RibbonTab2.Visibility = ElementVisibility.Collapsed
            'Pestaña de INfrastuctura
            RibbonTab1.Visibility = ElementVisibility.Collapsed
            'Pestaña de eventos
            RibbonTab3.Visibility = ElementVisibility.Collapsed
            'Iconos de proveedores
            RadRibbonBarGroup2.Visibility = ElementVisibility.Collapsed
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub MDI_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim dd As RadApplicationMenuDropDown = TryCast(Me.RadRibbonBar.RibbonBarElement.ApplicationButtonElement.DropDownMenu, RadApplicationMenuDropDown)
        Dim el As RadApplicationMenuDropDownElement = TryCast(dd.PopupElement, RadApplicationMenuDropDownElement)
        el.BottomContentElement.Visibility = ElementVisibility.Collapsed
        RadRibbonBar.RibbonBarElement.ApplicationMenuRightColumnWidth = 0

        'Version y usuario
        Dim varVersion As String = String.Empty
        varVersion = String.Format("<html><b>Versión:</b> {0} | <b>Usuario:</b> {1} | <b>Nombre:</b> {2} | <b>PC:</b> {3} | <b>IP:</b> {4}</html>", Version_Aplicacion, G_USER_LOGIN, G_USER_NAME, My.Computer.Name, dbSQL.fncGetIp)
        lblVersion.Text = varVersion

        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        dbSQL.setIdUsuario = G_USER_ID
        Me.AllowAero = False
        Dim _frmAccount As New FrmAccounts
        execCargaFormulario(FrmAccounts, Me)

        pgbIdle.Maximum = G_TIME_RESTART_APP * 60
        pgbIdle.Minimum = 0

        UpgradeMySetings()


        If G_LOCALDB Then
            execLocalDbAccess()
        End If

        tbPassword.IsSelected = True

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
        TimerClose.Interval = 100
        TimerClose.Enabled = False
        AddHandler TimerClose.Tick, AddressOf Timer1_Tick
    End Sub

    Private Sub removeItems()
        Try
            For Each item As RibbonTab In RadRibbonBar.CommandTabs
                For Each group As RadRibbonBarGroup In item.Items
                    For Each buton As RadButtonElement In group.Items
                        buton.Visibility = ElementVisibility.Collapsed
                    Next
                    group.Visibility = ElementVisibility.Collapsed
                Next
                item.Visibility = ElementVisibility.Collapsed
            Next
            'GeneraMenu()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnNuevoSrvAll_Click(sender As Object, e As EventArgs)
        AddAll()
    End Sub

    Private Sub AddAll()
        Try
            If Not ActiveMdiChild Is Nothing Then
                Dim frm As Object
                frm = Me.ActiveMdiChild
                frm.Invoke(New InvokeAccount(AddressOf frm.NuevoAll))
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnNuevoServer_Click(sender As Object, e As EventArgs) Handles btnNuevoServer.Click

        execCargaFormulario(FrmAccounts, Me)
        Call AddAll()
    End Sub

    Private Sub btnPassword_Click(sender As Object, e As EventArgs) Handles btnPassword.Click

        execCargaFormulario(FrmAccounts, Me)
    End Sub

    Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click

        execCargaFormulario(FrmUsers, Me)
    End Sub

    Private Sub btnProveedor_Click(sender As Object, e As EventArgs) Handles btnProveedor.Click

        execCargaFormulario(FrmProvAccess, Me)
    End Sub

    Private Sub btnAgregaAcceso_Click(sender As Object, e As EventArgs) Handles btnAgregaAcceso.Click

        execCargaFormulario(frmProvAccessAddAlter, Me)
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub btnChangePassword_Click(sender As Object, e As EventArgs) Handles btnChangePassword.Click
        Dim _frmchangepass As New frmchangepass
        _frmchangepass.ShowDialog(Me)
    End Sub

    Private Sub btnAbout_Click(sender As Object, e As EventArgs) Handles btnAbout.Click
        Dim _FrmAbout As New FrmAbout
        _FrmAbout.ShowDialog(Me)
    End Sub

    Private Sub btnArquitectura_Click(sender As Object, e As EventArgs) Handles btnArquitectura.Click
        Dim _FrmArchitecture As New FrmArchitecture
        _FrmArchitecture.ShowDialog(Me)
    End Sub

    Private Sub btnSistema_Click(sender As Object, e As EventArgs) Handles btnSistema.Click
        Dim _frmSistemOperative As New frmSistemOperative
        _frmSistemOperative.ShowDialog(Me)
    End Sub

    Private Sub btnWorkGroup_Click(sender As Object, e As EventArgs) Handles btnWorkGroup.Click
        Dim _frmWorkGroup As New frmWorkGroup
        _frmWorkGroup.ShowDialog(Me)
    End Sub

    Private Sub btnConfig_Click(sender As Object, e As EventArgs) Handles btnConfig.Click
        Dim _frmConfig As New FrmConfig
        _frmConfig.ShowDialog(Me)
    End Sub

    Private Sub btnRDP_Click(sender As Object, e As EventArgs) Handles btnRDP.Click
        frmRPDAdm.Show()
    End Sub

    Private Sub btnCertificados_Click(sender As Object, e As EventArgs) Handles btnCertificados.Click
        execCargaFormulario(frmCert, Me)
    End Sub


    Private Sub btnCalendar_Click(sender As Object, e As EventArgs) Handles btnCalendar.Click
        execCargaFormulario(frmCalendarInstall, Me)
    End Sub

    Private Sub btnSyncDB_Click(sender As Object, e As EventArgs) Handles btnSyncDB.Click
        execCargaFormulario(FrmDBSync, Me)
    End Sub
End Class