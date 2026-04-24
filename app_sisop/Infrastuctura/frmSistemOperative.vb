Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class frmSistemOperative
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
        CargaArquitectura()
        CargaDatos()
    End Sub

    Private Sub CargaArquitectura()
        Try
            Dim _DataTableArch As New DataTable
            _DataTableArch = dbSQL.fncSelect("*", "architecture")
            cmbArchitecture.DataSource = _DataTableArch
            cmbArchitecture.DisplayMember = "arc_name"
            cmbArchitecture.ValueMember = "arc_id"
            cmbArchitecture.SelectedIndex = -1
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub CargaDatos()
        Try
            Dim _DataTable As New DataTable
            Dim _Query As String = String.Empty

            _Query &= " SELECT "
            _Query &= " 		A.osys_id,"
            _Query &= " 		A.osys_name, "
            _Query &= " 		A.arc_id,"
            _Query &= " 		B.arc_name,	"
            _Query &= " 		A.osys_rdesktop, "
            _Query &= " 		A.osys_fileshare, "
            _Query &= " 		A.osys_terminal, "
            _Query &= " 		A.osys_sftp "
            _Query &= " FROM	"
            _Query &= " 		operative_system A"
            _Query &= " 	LEFT OUTER JOIN"
            _Query &= " 		architecture B"
            _Query &= " 	ON"
            _Query &= " 		B.arc_id = A.arc_id"

            _DataTable = dbSQL.fncSelect(_Query)

            dtgDatos.DataSource = _DataTable
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Try
            If txtSistemaop.Text.Length > 0 And cmbArchitecture.SelectedIndex >= 0 Then
                Dim varSql As String = String.Empty
                Dim varCampos As String = String.Empty

                If _ID = 0 Then

                    varCampos &= String.Format("osys_name, ")
                    varCampos &= String.Format("arc_id, ")
                    varCampos &= String.Format("osys_rdesktop, ")
                    varCampos &= String.Format("osys_terminal, ")
                    varCampos &= String.Format("osys_fileshare, ")
                    varCampos &= String.Format("osys_sftp ")

                    varSql &= String.Format("'{0}' ,", txtSistemaop.Text)
                    varSql &= String.Format("'{0}' ,", cmbArchitecture.SelectedValue)

                    If chkTerminal.CheckState = CheckState.Checked Then
                        varSql &= String.Format("1 ,")
                        varSql &= String.Format("0 ,")
                    Else
                        varSql &= String.Format("0 ,")
                        varSql &= String.Format("1 ,")
                    End If

                    If chkFileshare.CheckState = CheckState.Checked Then
                        varSql &= String.Format("1 ,")
                        varSql &= String.Format("0 ")
                    Else
                        varSql &= String.Format("0 ,")
                        varSql &= String.Format("1 ")
                    End If


                    dbSQL.transaccionInicia()
                    dbSQL.fncInsert("operative_system", varCampos, varSql, clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtSistemaop.Text = ""
                    cmbArchitecture.SelectedIndex = -1
                    rpvDepartamento.SelectedPage = rpListado
                    CargaDatos()
                    LimpiaControles()
                Else
                    varSql &= String.Format(" osys_name = '{0}' ,", txtSistemaop.Text)
                    varSql &= String.Format(" arc_id = '{0}' ,", cmbArchitecture.SelectedValue)

                    If chkTerminal.CheckState = CheckState.Checked Then
                        varSql &= String.Format(" osys_rdesktop = 1 ,")
                        varSql &= String.Format(" osys_terminal = 0 ,")
                    Else
                        varSql &= String.Format(" osys_rdesktop = 0 ,")
                        varSql &= String.Format(" osys_terminal = 1 ,")
                    End If

                    If chkFileshare.CheckState = CheckState.Checked Then
                        varSql &= String.Format(" osys_fileshare = 1, ")
                        varSql &= String.Format(" osys_sftp = 0")
                    Else
                        varSql &= String.Format(" osys_fileshare = 0, ")
                        varSql &= String.Format(" osys_sftp = 1")
                    End If

                    dbSQL.transaccionInicia()
                    dbSQL.fncUpdate("operative_system", varSql, String.Format("osys_id = {0}", _ID), _ID, clSQL.opcion.no)
                    dbSQL.transaccionTermina()
                    txtSistemaop.Text = ""
                    cmbArchitecture.SelectedIndex = -1
                    _ID = 0
                    rpvDepartamento.SelectedPage = rpListado
                    CargaDatos()
                    LimpiaControles()
                End If
            End If
        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub


    Private Sub dtgDatos_CellDoubleClick1(sender As Object, e As UI.GridViewCellEventArgs) Handles dtgDatos.CellDoubleClick
        Try
            rpvDepartamento.SelectedPage = rpNuevo
            rpNuevo.Text = "Actualizar"
            RadGroupBox2.Text = "Actualizar"

            txtSistemaop.Text = dtgDatos.Rows(e.RowIndex).Cells("osys_name").Value
            cmbArchitecture.SelectedValue = dtgDatos.Rows(e.RowIndex).Cells("arc_id").Value

            _ID = dtgDatos.Rows(e.RowIndex).Cells("osys_id").Value

            If CBool(dtgDatos.Rows(e.RowIndex).Cells("osys_terminal").Value) Then
                chkConsole.CheckState = CheckState.Checked
            Else
                chkTerminal.CheckState = CheckState.Checked
            End If

            If CBool(dtgDatos.Rows(e.RowIndex).Cells("osys_fileshare").Value) Then
                chkFileshare.CheckState = CheckState.Checked
            Else
                chksftp.CheckState = CheckState.Checked
            End If

        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub btnCanc_Click(sender As Object, e As EventArgs) Handles btnCanc.Click
        rpvDepartamento.SelectedPage = rpListado
    End Sub

    Private Sub rpvDepartamento_SelectedPageChanged(sender As Object, e As EventArgs) Handles rpvDepartamento.SelectedPageChanged
        If rpvDepartamento.SelectedPage.Name = rpListado.Name Then
            LimpiaControles()
        End If
    End Sub

    Private Sub LimpiaControles()
        txtSistemaop.Text = ""
        cmbArchitecture.SelectedIndex = -1
        chkTerminal.CheckState = CheckState.Checked
        chkFileshare.CheckState = CheckState.Checked

        chksftp.CheckState = CheckState.Unchecked
        chkConsole.CheckState = CheckState.Unchecked
        rpNuevo.Text = "Nuevo"
        RadGroupBox2.Text = "Nuevo"

        _ID = 0
    End Sub

End Class
