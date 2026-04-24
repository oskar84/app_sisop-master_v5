Imports Telerik.WinControls.UI
Imports Telerik.WinControls

Public Class FrmUsers
    Private _UserMenu As RadContextMenu
    Private _IDUser As Integer = 0
    Private _NameUSer As String = String.Empty
    Private _FLagConsulta As Boolean = False

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
        Me.WindowState = vbNormal
        Me.StartPosition = FormStartPosition.CenterParent
    End Sub

    Public Property SelectUser As Boolean
        Get
            Return _FLagConsulta
        End Get
        Set(value As Boolean)
            _FLagConsulta = value
        End Set
    End Property

    Public Property IDUser As Integer
        Get
            Return _IDUser
        End Get
        Set(value As Integer)
            _IDUser = value
        End Set
    End Property

    Public Property NameUser As String
        Get
            Return _NameUSer
        End Get
        Set(value As String)
            _NameUSer = value
        End Set
    End Property

    Private Sub FrmUsers_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.F5 Then
            btnRefresh_Click(sender, e)
        End If
    End Sub

    Private Sub FrmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtgUsuarios.MasterTemplate.ShowHeaderCellButtons = True
        dtgUsuarios.EnableAlternatingRowColor = True
        CargaUsuarios()
        If _FLagConsulta Then
            Me.Size = New Size(639, 374)
            dtgUsuarios.Columns(4).IsVisible = False
            dtgUsuarios.Columns(5).IsVisible = False
            dtgUsuarios.Columns(6).IsVisible = False
            dtgUsuarios.Columns(7).IsVisible = False
            dtgUsuarios.Columns(8).IsVisible = False
            dtgUsuarios.Columns(9).IsVisible = False
            dtgUsuarios.Columns(10).IsVisible = False
            RadCommandBar1.Dispose()
        End If
    End Sub

    Private Sub GeneraMenu()
        Try
            _UserMenu = New RadContextMenu
            _UserMenu.ThemeName = "TelerikMetroBlue"

            Dim _menuPassword As New RadMenuItem("Cambiar Password")
            AddHandler _menuPassword.Click, AddressOf userPassword
            _menuPassword.Image = My.Resources.employee_man_key16x16
            _UserMenu.Items.Add(_menuPassword)

            Dim _menuDesbloq As New RadMenuItem("Desbloquear")
            AddHandler _menuDesbloq.Click, AddressOf userDesbloq
            _menuDesbloq.Image = My.Resources.employee_man_unlock16x16
            _UserMenu.Items.Add(_menuDesbloq)

            Dim _menuBloq As New RadMenuItem("Bloquear")
            AddHandler _menuBloq.Click, AddressOf userbloq
            _menuBloq.Image = My.Resources.employee_man_lock16x16
            _UserMenu.Items.Add(_menuBloq)

            Dim _menuEditUser As New RadMenuItem("Editar")
            AddHandler _menuEditUser.Click, AddressOf EditUser
            _menuEditUser.Image = My.Resources.employee_man_edit16x16
            _UserMenu.Items.Add(_menuEditUser)

            Dim _menuActive As New RadMenuItem("Activar")
            AddHandler _menuActive.Click, AddressOf userActive
            _menuActive.Image = My.Resources.employee_man16x16
            _UserMenu.Items.Add(_menuActive)

            Dim _menuInactive As New RadMenuItem("Deshabilitar")
            AddHandler _menuInactive.Click, AddressOf userDisable
            _menuInactive.Image = My.Resources.employee_man_disable16x16
            _UserMenu.Items.Add(_menuInactive)

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para debloquear un usuario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub userDesbloq()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("usu_bloq = 0, ")
            varSQL &= String.Format("usu_fail = 0 ")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("usuario", varSQL, String.Format("usu_id = {0}", dtgUsuarios.CurrentRow.Cells("usu_id").Value), dtgUsuarios.CurrentRow.Cells("usu_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            CargaUsuarios()
        Catch ex As Exception
            dbSQL.transaccionTermina()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para bloquear un usuario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub userbloq()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("usu_bloq = 1 ")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("usuario", varSQL, String.Format("usu_id = {0}", dtgUsuarios.CurrentRow.Cells("usu_id").Value), dtgUsuarios.CurrentRow.Cells("usu_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            CargaUsuarios()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    ''' <summary>
    ''' Funcion para Cambiar el password de un usuario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub userPassword()
        Try
            Dim _frmchangepass As New frmchangepass
            _frmchangepass.userID = dtgUsuarios.CurrentRow.Cells("usu_id").Value
            _frmchangepass._ResetPassword = True
            _frmchangepass.ShowDialog(Me)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para inabilitar un usuario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub userDisable()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("usu_stat = 0")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("usuario", varSQL, String.Format("usu_id = {0}", dtgUsuarios.CurrentRow.Cells("usu_id").Value), dtgUsuarios.CurrentRow.Cells("usu_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            CargaUsuarios()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Funcion para activar un usuario inactivo
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub userActive()
        Try
            Dim varSQL As String = String.Empty
            varSQL = String.Format("usu_stat = 1, ")
            varSQL &= String.Format("usu_fail = 0 ")
            dbSQL.transaccionInicia()
            dbSQL.fncUpdate("usuario", varSQL, String.Format("usu_id = {0}", dtgUsuarios.CurrentRow.Cells("usu_id").Value), dtgUsuarios.CurrentRow.Cells("usu_id").Value, clSQL.opcion.no)
            dbSQL.transaccionTermina()
            CargaUsuarios()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaUsuarios()
        Try
            Dim _dataTable As New DataTable
            Dim varSQL As String = String.Empty
            varSQL = "SELECT "
            varSQL &= "		A.usu_id, "
            varSQL &= "		A.usu_name, "
            varSQL &= "		A.usu_login, "
            varSQL &= "		A.usu_mail, "
            varSQL &= "		A.usu_stat, "
            varSQL &= "		CASE A.usu_stat "
            varSQL &= "		WHEN  1  THEN 'Activo' "
            varSQL &= "		WHEN 0 THEN 'Inactivo'	"
            varSQL &= "		END		AS usu_name_stat, "
            varSQL &= "		A.usu_bloq, "
            varSQL &= "		CASE A.usu_bloq "
            varSQL &= "		WHEN 1 THEN 'Bloqueado' "
            varSQL &= "		WHEN 0 THEN 'No bloqueado' "
            varSQL &= "		END		AS usu_name_bloq, "
            varSQL &= "		A.usu_fail, "
            varSQL &= "		A.usu_create, "
            varSQL &= "		A.usu_flogin, "
            varSQL &= "		A.grup_id, "
            varSQL &= "     B.grup_name "
            varSQL &= "FROM "
            varSQL &= "		usuario A "
            varSQL &= "	LEFT OUTER JOIN "
            varSQL &= "		grupo B "
            varSQL &= "	ON "
            varSQL &= "		A.grup_id = B.grup_id "
            If _FLagConsulta Then
                varSQL &= " WHERE  A.grup_id < 3 and A.usu_stat != 0"
            End If
            varSQL &= "	ORDER BY  "
            varSQL &= "	    A.usu_login "

            _dataTable = dbSQL.fncSelect(varSQL)
            dtgUsuarios.DataSource = _dataTable
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        Dim _frmUser As New FrmUser
        _frmUser.ShowDialog(Me)
        CargaUsuarios()
    End Sub

    Private Sub dtgUsuarios_ContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs) Handles dtgUsuarios.ContextMenuOpening
        If Not _FLagConsulta Then
            If dtgUsuarios.CurrentRow.Index >= 0 Then
                GeneraMenu()
                e.ContextMenu = _UserMenu.DropDown
            End If
        End If
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        EditUser()
    End Sub

    Private Sub EditUser()
        Try
            If dtgUsuarios.CurrentRow.Index >= 0 Then
                Dim _frmUser As New FrmUser
                _frmUser.userGroup = dtgUsuarios.CurrentRow.Cells("grup_id").Value
                _frmUser.userID = dtgUsuarios.CurrentRow.Cells("usu_id").Value
                _frmUser.userLogin = dtgUsuarios.CurrentRow.Cells("usu_login").Value
                _frmUser.userMail = dtgUsuarios.CurrentRow.Cells("usu_mail").Value
                _frmUser.userNombre = dtgUsuarios.CurrentRow.Cells("usu_name").Value
                _frmUser.userStat = dtgUsuarios.CurrentRow.Cells("usu_stat").Value
                _frmUser.userBloq = dtgUsuarios.CurrentRow.Cells("usu_bloq").Value
                _frmUser.ShowDialog(Me)
                CargaUsuarios()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        CargaUsuarios()
    End Sub

    Private Sub dtgUsuarios_CellDoubleClick(sender As Object, e As GridViewCellEventArgs) Handles dtgUsuarios.CellDoubleClick
        Try
            If _FLagConsulta Then
                _IDUser = dtgUsuarios.CurrentRow.Cells(0).Value
                _NameUSer = dtgUsuarios.CurrentRow.Cells(1).Value
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class
