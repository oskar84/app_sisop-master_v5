Imports Telerik.WinControls
Imports Telerik.WinControls.Enumerations
Imports System.Net

Public Class FrmAddNetwork

    Private _id As Integer
    Private _idServer As Integer
    Private _IP As String
    Private _NAT As String
    Private _Stat As String
    Private _FlagCarga As Boolean = False

    Public Property networkID As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property networkIDServer As Integer
        Get
            Return Nothing
        End Get
        Set(value As Integer)
            _idServer = value
        End Set
    End Property

    Public Property networkIP As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _IP = value
        End Set
    End Property

    Public Property networkNAT As String
        Get
            Return Nothing
        End Get
        Set(value As String)
            _NAT = value
        End Set
    End Property

    Public Property networkStat As Boolean
        Get
            Return Nothing
        End Get
        Set(value As Boolean)
            _Stat = value
        End Set
    End Property

    Public Property flagCarga As Boolean
        Get
            Return _FlagCarga
        End Get
        Set(value As Boolean)

        End Set
    End Property
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub FrmAddNetwork_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmAddNetwork_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _id > 0 Then
            txtIP.Text = _IP
            txtNat.Text = _NAT
            If _Stat Then
                btnActivo.ToggleState = ToggleState.On
            Else
                btnActivo.ToggleState = ToggleState.Off
            End If
            Me.Text = "Editar Direccion"
        End If
    End Sub

    Private Sub execGraba()
        Try
            If fncValidaControles() Then
                Dim varSQLCampos As String = String.Empty
                Dim varSQLValores As String = String.Empty

                varSQLCampos = "net_ip,"

                If txtNAT.Text.Replace(" ", "").Length > 3 Then
                    varSQLCampos &= " net_nat, "
                End If

                varSQLCampos &= " net_stat, srv_id"

                varSQLValores = String.Format("'{0}', ", txtIP.Text.Replace(" ", ""))

                If txtNat.Text.Replace(" ", "").Length > 3 Then
                    varSQLValores &= String.Format("'{0}', ", txtNat.Text.Replace(" ", ""))
                End If

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQLValores &= String.Format("1, ")
                Else
                    varSQLValores &= String.Format("0, ")
                End If

                varSQLValores &= String.Format("{0} ", _idServer)

                dbSQL.transaccionInicia()
                dbSQL.fncInsert("network", varSQLCampos, varSQLValores, clSQL.opcion.no)
                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub execActualiza()
        Try
            If fncValidaControles() Then
                Dim varSQL As String = String.Empty
                varSQL = String.Format("net_ip = '{0}', ", txtIP.Text)

                If txtNAT.Text.Replace(" ", "").Length > 3 Then
                    varSQL &= String.Format("net_nat = '{0}', ", txtNAT.Text)
                End If

                If btnActivo.ToggleState = ToggleState.On Then
                    varSQL &= String.Format("net_stat = 1, ")
                Else
                    varSQL &= String.Format("net_stat = 0, ")
                End If
                varSQL &= String.Format("srv_id = {0} ", _idServer)

                dbSQL.transaccionInicia()
                dbSQL.fncUpdate("network", varSQL, String.Format("net_id = {0}", _id), _id, clSQL.opcion.no)
                dbSQL.transaccionTermina()
                _FlagCarga = True
                Me.Close()
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Function IsAddressValid(ByVal addrString As String) As Boolean

        Dim address As IPAddress = Nothing
        Return IPAddress.TryParse(addrString, address)

    End Function



    Private Function fncValidaControles() As Boolean
        Try
            Dim _Flag As Boolean = True

            If IsAddressValid((txtIP.Text.Replace(" ", ""))) Then
                If _id > 0 Then
                    If Not dbSQL.fncRegistroExiste("net_ip", "network", String.Format("(net_ip = '{0}' or net_nat = '{0}') AND net_id NOT IN ({1})", txtIP.Text, _id)) Then
                        ErrorPro.SetError(txtIP, "")
                    Else
                        ErrorPro.SetError(txtIP, "Esta IP ya se encuentra en uso")
                        _Flag = False
                    End If
                Else
                    If Not dbSQL.fncRegistroExiste("net_ip", "network", String.Format("net_ip = '{0}' or net_nat = '{0}'", txtIP.Text)) Then
                        ErrorPro.SetError(txtIP, "")
                    Else
                        ErrorPro.SetError(txtIP, "Esta IP ya se encuentra en uso")
                        _Flag = False
                    End If
                End If
            Else
                ErrorPro.SetError(txtIP, "Ingrese una IP Valida")
                _Flag = False
            End If

            If txtNAT.Text.Replace(" ", "").Length > 3 Then
                If IsAddressValid((txtNAT.Text.Replace(" ", ""))) Then
                    If _id > 0 Then
                        If Not dbSQL.fncRegistroExiste("net_nat", "network", String.Format("(net_ip = '{0}' or net_nat = '{0}') AND net_id NOT IN ({1})", txtIP.Text, _id)) Then
                            ErrorPro.SetError(txtNAT, "")
                        Else
                            ErrorPro.SetError(txtNAT, "Esta NAT ya se encuentra en uso")
                            _Flag = False
                        End If
                    Else
                        If Not dbSQL.fncRegistroExiste("net_nat", "network", String.Format("net_ip = '{0}' or net_nat = '{0}'", txtIP.Text)) Then
                            ErrorPro.SetError(txtNAT, "")
                        Else
                            ErrorPro.SetError(txtNAT, "Esta NAT ya se encuentra en uso")
                            _Flag = False
                        End If
                    End If
                Else
                    ErrorPro.SetError(txtNAT, "Ingrese una NAT Valida")
                    _Flag = False
                End If
            End If
            Return _Flag
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            Return False
        End Try
    End Function

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If _id > 0 Then
            execActualiza()
        Else
            execGraba()
        End If
    End Sub

    Private Sub btnActivo_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles btnActivo.ToggleStateChanged
        If Not (btnActivo.ToggleState = ToggleState.On) Then
            btnActivo.Image = My.Resources.ip_disable16x16
            btnActivo.Text = "Inactivo"
        Else
            btnActivo.Image = My.Resources.ip16x16
            btnActivo.Text = "Activo"
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
