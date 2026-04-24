Imports Telerik.WinControls
Imports Telerik.WinControls.UI.Localization

Public Class frmWorkGroup
    Private _ID As Integer = 0
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)
    End Sub

    Private Sub FrmArchitecture_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmArchitecture_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        CargaDatos()
    End Sub

    Private Sub CargaDatos()
        Try
            Dim _DataTable As New DataTable
            _DataTable = dbSQL.fncSelect("*", "workgroup")
            dtgDatos.DataSource = _DataTable
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Try
            If txtWorkGroup.Text.Length > 0 Then
                If _ID = 0 Then
                    dbSQL.transaccionInicia()
                    dbSQL.fncInsert("workgroup", "wgr_name, wgr_id_parent", String.Format("'{0}', 0", txtWorkGroup.Text.ToString.ToUpper), clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtWorkGroup.Text = ""
                    CargaDatos()
                Else
                    dbSQL.transaccionInicia()
                    dbSQL.fncUpdate("workgroup", String.Format("wgr_name = '{0}'", txtWorkGroup.Text.ToString.ToUpper), _
                                    String.Format("wgr_id = {0}", _ID), _ID, clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtWorkGroup.Text = ""
                    _ID = 0
                    CargaDatos()
                End If
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try

    End Sub

    Private Sub dtgDatos_CellDoubleClick(sender As Object, e As UI.GridViewCellEventArgs) Handles dtgDatos.CellDoubleClick
        Try
            If e.RowIndex >= 0 Then
                _ID = dtgDatos.Rows(e.RowIndex).Cells("wgr_id").Value
                txtWorkGroup.Text = dtgDatos.Rows(e.RowIndex).Cells("wgr_name").Value
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class
