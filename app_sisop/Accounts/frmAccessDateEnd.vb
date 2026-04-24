Imports Telerik.WinControls

Public Class FrmAccessDateEnd
    Private _DateBegin As String = String.Empty
    Private _DateEnd As String = String.Empty
    Private _IDAccess As Integer = 0
    Private _IDUser As Integer = 0
    Private _FlagCarga As Boolean = False

    Public Property frmFlagCargas As Boolean
        Get
            Return _FlagCarga
        End Get
        Set(value As Boolean)
            _FlagCarga = value
        End Set
    End Property

    Public Property frmDateEnd As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _DateEnd = value
        End Set
    End Property

    Public Property frmDateBegin As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _DateBegin = value
        End Set
    End Property

    Public Property frmIDAccess As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _IDAccess = value
        End Set
    End Property

    Public Property frmIDUser As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _IDUser = value
        End Set
    End Property

    Private Sub FrmAccessDateEnd_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Grabar()
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub


    Private Sub Grabar()
        Try
            If validaCambio() Then
                Dim varQuery As String = String.Empty
                varQuery &= String.Format("pacc_date_end = '{0}', ", dtpEnd.Text)
                varQuery &= String.Format("pacc_stat = 1")
                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("provider_access", varQuery, "pacc_id = " & _IDAccess, _IDAccess, clSQL.opcion.no)
                dbSQL.fncExecuteSql("exec sp_access_notify_time " & _IDAccess & ", '" & G_USER_NAME & "'")
                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Function validaCambio() As Boolean
        Try
            Dim _Flag As Boolean = True

            If CType(dtpEnd.Text, Date) < CType(_DateEnd, Date) Then
                _Flag = False
                lblMessage.Visible = True
                lblMessage.Text = "La fecha debe ser mayor a la actual"
            End If

            Dim varWhere As String = String.Empty
            varWhere &= String.Format(" ('{0}' between pacc_date_start and pacc_date_end ", _DateBegin)
            varWhere &= String.Format(" OR '{0}' between pacc_date_start and pacc_date_end) ", _DateEnd)
            varWhere &= String.Format(" AND usu_id  = {0} ", _IDUser)
            varWhere &= String.Format(" AND pacc_stat = 1 ")
            varWhere &= String.Format(" AND NOT pacc_id IN ({0}) ", _IDAccess)

            If dbSQL.fncRegistroExiste("pacc_id", "provider_access", varWhere) Then
                _Flag = False
                lblMessage.Visible = True
                lblMessage.Text = "Ya tiene un acceso dentro el horario seleccionado"
            End If

            Return _Flag
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return False
        End Try
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub FrmAccessDateEnd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpEnd.Value = _DateEnd
    End Sub
End Class
