<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUsers
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim GridViewTextBoxColumn1 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn2 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn3 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn4 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn5 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn6 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn7 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn8 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn9 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn10 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn11 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnNuevo = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnEditar = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.dtgUsuarios = New Telerik.WinControls.UI.RadGridView()
        Me.TelerikMetroBlueTheme = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.dtgUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgUsuarios.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1, Me.CommandBarRowElement2})
        Me.RadCommandBar1.Size = New System.Drawing.Size(631, 60)
        Me.RadCommandBar1.TabIndex = 0
        Me.RadCommandBar1.Text = "Nuevo Usuario"
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        Me.CommandBarRowElement1.Text = ""
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.Alignment = System.Drawing.ContentAlignment.TopLeft
        Me.CommandBarStripElement1.AutoSize = False
        Me.CommandBarStripElement1.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.[Auto]
        Me.CommandBarStripElement1.Bounds = New System.Drawing.Rectangle(0, 0, 104, 30)
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnNuevo, Me.CommandBarSeparator2, Me.btnEditar, Me.CommandBarSeparator1, Me.btnRefresh})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        '
        'btnNuevo
        '
        Me.btnNuevo.DisplayName = "CommandBarButton1"
        Me.btnNuevo.Image = Global.Erp.My.Resources.Resources.employee_man_add16x16
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Text = "Nuevo Usuario"
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.AccessibleDescription = "CommandBarSeparator2"
        Me.CommandBarSeparator2.AccessibleName = "CommandBarSeparator2"
        Me.CommandBarSeparator2.DisplayName = "CommandBarSeparator2"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'btnEditar
        '
        Me.btnEditar.DisplayName = "CommandBarButton2"
        Me.btnEditar.Image = Global.Erp.My.Resources.Resources.employee_man_edit16x16
        Me.btnEditar.Name = "btnEditar"
        Me.btnEditar.Text = "Editar Usuario"
        '
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.AccessibleDescription = "CommandBarSeparator1"
        Me.CommandBarSeparator1.AccessibleName = "CommandBarSeparator1"
        Me.CommandBarSeparator1.DisplayName = "CommandBarSeparator1"
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
        '
        'btnRefresh
        '
        Me.btnRefresh.DisplayName = "CommandBarButton1"
        Me.btnRefresh.Image = Global.Erp.My.Resources.Resources.employee_man_update16x16
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Text = "Refrescar"
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadGroupBox1.Controls.Add(Me.dtgUsuarios)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(0, 36)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(631, 307)
        Me.RadGroupBox1.TabIndex = 1
        '
        'dtgUsuarios
        '
        Me.dtgUsuarios.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtgUsuarios.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically
        Me.dtgUsuarios.EnableFastScrolling = True
        Me.dtgUsuarios.Location = New System.Drawing.Point(5, 7)
        '
        '
        '
        Me.dtgUsuarios.MasterTemplate.AllowAddNewRow = False
        Me.dtgUsuarios.MasterTemplate.AllowColumnChooser = False
        Me.dtgUsuarios.MasterTemplate.AllowColumnHeaderContextMenu = False
        Me.dtgUsuarios.MasterTemplate.AllowDeleteRow = False
        Me.dtgUsuarios.MasterTemplate.AllowEditRow = False
        Me.dtgUsuarios.MasterTemplate.AutoGenerateColumns = False
        Me.dtgUsuarios.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "usu_id"
        GridViewTextBoxColumn1.HeaderText = "usu_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "usu_id"
        GridViewTextBoxColumn2.FieldName = "usu_name"
        GridViewTextBoxColumn2.HeaderText = "Nombre"
        GridViewTextBoxColumn2.Name = "usu_name"
        GridViewTextBoxColumn2.Width = 89
        GridViewTextBoxColumn3.FieldName = "usu_login"
        GridViewTextBoxColumn3.HeaderText = "Usuario"
        GridViewTextBoxColumn3.Name = "usu_login"
        GridViewTextBoxColumn3.Width = 89
        GridViewTextBoxColumn4.FieldName = "usu_mail"
        GridViewTextBoxColumn4.HeaderText = "Correo"
        GridViewTextBoxColumn4.Name = "usu_mail"
        GridViewTextBoxColumn4.Width = 89
        GridViewTextBoxColumn5.FieldName = "usu_stat"
        GridViewTextBoxColumn5.HeaderText = "usu_stat"
        GridViewTextBoxColumn5.IsVisible = False
        GridViewTextBoxColumn5.Name = "usu_stat"
        GridViewTextBoxColumn6.FieldName = "usu_name_stat"
        GridViewTextBoxColumn6.HeaderText = "Estado"
        GridViewTextBoxColumn6.Name = "usu_name_stat"
        GridViewTextBoxColumn6.Width = 89
        GridViewTextBoxColumn7.FieldName = "usu_bloq"
        GridViewTextBoxColumn7.HeaderText = "usu_bloq"
        GridViewTextBoxColumn7.IsVisible = False
        GridViewTextBoxColumn7.Name = "usu_bloq"
        GridViewTextBoxColumn8.FieldName = "usu_name_bloq"
        GridViewTextBoxColumn8.HeaderText = "Bloqueado"
        GridViewTextBoxColumn8.Name = "usu_name_bloq"
        GridViewTextBoxColumn8.Width = 89
        GridViewTextBoxColumn9.FieldName = "usu_create"
        GridViewTextBoxColumn9.HeaderText = "Creado"
        GridViewTextBoxColumn9.Name = "usu_create"
        GridViewTextBoxColumn9.Width = 89
        GridViewTextBoxColumn10.FieldName = "grup_id"
        GridViewTextBoxColumn10.HeaderText = "grup_id"
        GridViewTextBoxColumn10.IsVisible = False
        GridViewTextBoxColumn10.Name = "grup_id"
        GridViewTextBoxColumn11.FieldName = "grup_name"
        GridViewTextBoxColumn11.HeaderText = "Grupo"
        GridViewTextBoxColumn11.Name = "grup_name"
        GridViewTextBoxColumn11.Width = 92
        Me.dtgUsuarios.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3, GridViewTextBoxColumn4, GridViewTextBoxColumn5, GridViewTextBoxColumn6, GridViewTextBoxColumn7, GridViewTextBoxColumn8, GridViewTextBoxColumn9, GridViewTextBoxColumn10, GridViewTextBoxColumn11})
        Me.dtgUsuarios.MasterTemplate.EnableFiltering = True
        Me.dtgUsuarios.MasterTemplate.ShowFilteringRow = False
        Me.dtgUsuarios.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgUsuarios.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.dtgUsuarios.Name = "dtgUsuarios"
        Me.dtgUsuarios.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.None
        Me.dtgUsuarios.Size = New System.Drawing.Size(621, 295)
        Me.dtgUsuarios.TabIndex = 0
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "CommandBarStripElement2"
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        '
        'FrmUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(631, 344)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(639, 326)
        Me.Name = "FrmUsers"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Usuarios"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        CType(Me.dtgUsuarios.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents dtgUsuarios As Telerik.WinControls.UI.RadGridView
    Friend WithEvents btnNuevo As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnEditar As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents TelerikMetroBlueTheme As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnRefresh As Telerik.WinControls.UI.CommandBarButton
End Class

