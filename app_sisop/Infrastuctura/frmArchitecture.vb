Imports Telerik.WinControls

Public Class FrmArchitecture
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
        CargaDatos()
    End Sub

    Private Sub CargaDatos()
        Try
            Dim _DataTable As New DataTable
            _DataTable = dbSQL.fncSelect("*", "architecture")
            dtgDatos.DataSource = _DataTable
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Try
            If txtArquitectura.Text.Length > 0 Then
                If _ID = 0 Then
                    dbSQL.transaccionInicia()
                    dbSQL.fncInsert("architecture", "arc_name", String.Format("'{0}'", txtArquitectura.Text), clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtArquitectura.Text = ""
                    CargaDatos()
                Else
                    dbSQL.transaccionInicia()
                    dbSQL.fncUpdate("architecture", String.Format("arc_name = '{0}'", txtArquitectura.Text), _
                                    String.Format("arc_id = {0}", _ID), _ID, clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtArquitectura.Text = ""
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
                _ID = dtgDatos.Rows(e.RowIndex).Cells("arc_id").Value
                txtArquitectura.Text = dtgDatos.Rows(e.RowIndex).Cells("arc_name").Value
            End If
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub
End Class
