Imports Telerik.WinControls

Public Class FrmKeyLoggerView
    Private _Pacc_id As Integer = 0
    Private _FlagState As Boolean = True
    Private _DateStart As String = String.Empty
    Private _DateEnd As String = String.Empty
    Private _Motivo As String = String.Empty
    Private _Usuario As String = String.Empty
    Private _Proveedor As String = String.Empty



    'Variable que tiene el ultimo ID
    Private _IDCount As String = 0

    Public Property AccessId As Integer
        Get
            Return _Pacc_id
        End Get
        Set(value As Integer)
            _Pacc_id = value
        End Set
    End Property

    Public Property AccessState As Boolean
        Get
            Return _FlagState
        End Get
        Set(value As Boolean)
            _FlagState = value
        End Set
    End Property

    Public Property AccessUser As String
        Get
            Return _Usuario
        End Get
        Set(value As String)
            _Usuario = value
        End Set
    End Property

    Public Property AccessProveedor As String
        Get
            Return _Proveedor
        End Get
        Set(value As String)
            _Proveedor = value
        End Set
    End Property

    Public Property AccessMotivo As String
        Get
            Return _Motivo
        End Get
        Set(value As String)
            _Motivo = value
        End Set
    End Property

    Public Property AccessDateStart As String
        Get
            Return _DateStart
        End Get
        Set(value As String)
            _DateStart = value
        End Set
    End Property

    Public Property AccessDateEnd As String
        Get
            Return _DateEnd
        End Get
        Set(value As String)
            _DateEnd = value
        End Set
    End Property


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub CargaDatos()
        Try
            Dim varSQL As String = String.Empty
            Dim _DataTable As New DataTable
            varSQL = "SELECT * FROM key_logger WHERE pacc_id = " & _Pacc_id
            _DataTable = dbSQL.fncSelect(varSQL)

            dtgKey.DataSource = _DataTable
            dtgKey.TableElement.ScrollToRow(dtgKey.Rows.Count)
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnRealTime_Click(sender As Object, e As EventArgs) Handles btnRealTime.Click
        If btnRealTime.ToggleState = Enumerations.ToggleState.Off Then
            btnRealTime.Image = My.Resources.clock_delete16x16
            tmLive.Enabled = True
        Else
            btnRealTime.Image = My.Resources.clock16x16
            tmLive.Enabled = False
        End If
    End Sub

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

    Private Sub Form1_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Try
            TimerClose.Enabled = False
            MDI.pgbIdle.Value1 = 0
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub FrmKeyLoggerView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpStart.Text = _DateStart
        dtpEnd.Text = _DateEnd
        txtMotivo.Text = _Motivo
        txtUser.Text = _Usuario
        txtProveedor.Text = _Proveedor

        If _FlagState Then
            btnRealTime.Enabled = True
        Else
            btnRealTime.Enabled = False
        End If

        dtgKey.EnableAlternatingRowColor = True
        CargaDatos()
    End Sub

    Private Sub tmLive_Tick(sender As Object, e As EventArgs) Handles tmLive.Tick
        CargaDatos()
    End Sub
End Class
