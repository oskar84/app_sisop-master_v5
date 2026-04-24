Imports Telerik.WinControls
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports System.ComponentModel

Public Class frmAppointment

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub frmAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargaEventos()
    End Sub

    Private Sub CargaEventos()
        Try
            Dim _DataTable As New DataTable

            _DataTable = dbSQL.fncSelect("SELECT * FROM appointment")

            rGantt.DataSource = _DataBase

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class

