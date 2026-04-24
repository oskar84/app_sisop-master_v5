Imports Telerik.WinControls

Public Class FrmConfig

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub FrmConfig_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub


    Private Sub FrmConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargaDatos()
    End Sub

    Private Sub cargaDatos()
        chkTimeActive.Checked = G_TIME_ACTIVE
        txtTime.Value = G_TIME_RESTART_APP
        If G_FORM_START = "MDI" Then
            radFrmMDI.CheckState = CheckState.Checked
        Else
            radFrmRDP.CheckState = CheckState.Checked
        End If

        chkDBSync.Checked = CBool(G_SYNCDB)
        dtpHour.Value = G_SYNCDBTIME

        Dim _Dates As String() = G_SYNCDBDATE.Split(",")
        For x As Integer = 0 To _Dates.Length - 1
            Select Case _Dates(x)
                Case 1
                    chkLunes.Checked = True
                Case 2
                    chkMartes.Checked = True
                Case 3
                    chkMiercoles.Checked = True
                Case 4
                    chkJueves.Checked = True
                Case 5
                    chkViernes.Checked = True
            End Select
        Next
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        G_TIME_ACTIVE = chkTimeActive.Checked
        G_TIME_RESTART_APP = txtTime.Value
        If radFrmMDI.CheckState = CheckState.Checked Then
            G_FORM_START = "MDI"
        Else
            G_FORM_START = "frmRDPAdm"
        End If

        G_SYNCDB = chkDBSync.Checked

        Dim _Dates As String = String.Empty
        If chkLunes.Checked Then
            _Dates &= "1,"
        End If

        If chkMartes.Checked Then
            _Dates &= "2,"
        End If

        If chkMiercoles.Checked Then
            _Dates &= "3,"
        End If

        If chkJueves.Checked Then
            _Dates &= "4,"
        End If

        If chkViernes.Checked Then
            _Dates &= "5,"
        End If

        G_SYNCDBDATE = _Dates

        Me.Close()
    End Sub

    Private Sub chkDBSync_ToggleStateChanged(sender As Object, args As UI.StateChangedEventArgs) Handles chkDBSync.ToggleStateChanged
        If chkDBSync.Checked Then
            chkLunes.Enabled = True
            chkMartes.Enabled = True
            chkMiercoles.Enabled = True
            chkJueves.Enabled = True
            chkViernes.Enabled = True
            dtpHour.Enabled = True
            lblHora.Enabled = True
        Else
            chkLunes.Enabled = False
            chkMartes.Enabled = False
            chkMiercoles.Enabled = False
            chkJueves.Enabled = False
            chkViernes.Enabled = False
            dtpHour.Enabled = False
            lblHora.Enabled = False
        End If
    End Sub
End Class
