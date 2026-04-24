Public Class FrmProveedorSearch
    Private _Title As String = String.Empty
    Private _Proveedor As Boolean = False
    Private _Id As Integer = 0
    Private _Nombre As String = String.Empty

    Public Property frmNombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property frmTitle As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _Title = value
        End Set
    End Property

    Public Property frmProveedor As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _Proveedor = value
        End Set
    End Property

    Public Property frmID As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property

    Private Sub FrmProveedorSearch_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BuscaUsuarios(ByVal _Name As String)
        Try
            If _Name.Length > 0 Then
                Dim _datatable As New DataTable
                Dim varSQL As String = String.Empty



                _datatable = dbSQL.fncSelect(varSQL)
                dtgUsers.DataSource = _datatable
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub txtBusqueda_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBusqueda.KeyDown
        If e.KeyCode = Keys.Enter Then
            BuscaUsuarios(txtBusqueda.Text)
        End If
    End Sub
End Class
