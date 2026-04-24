<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProveedorSearch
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
        Me.txtBusqueda = New Telerik.WinControls.UI.RadTextBox()
        Me.dtgUsers = New Telerik.WinControls.UI.RadGridView()
        CType(Me.txtBusqueda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgUsers.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtBusqueda
        '
        Me.txtBusqueda.Location = New System.Drawing.Point(13, 12)
        Me.txtBusqueda.Name = "txtBusqueda"
        Me.txtBusqueda.Size = New System.Drawing.Size(220, 20)
        Me.txtBusqueda.TabIndex = 4
        '
        'dtgUsers
        '
        Me.dtgUsers.AutoSizeRows = True
        Me.dtgUsers.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically
        Me.dtgUsers.EnableFastScrolling = True
        Me.dtgUsers.Location = New System.Drawing.Point(13, 39)
        '
        'dtgUsers
        '
        Me.dtgUsers.MasterTemplate.AllowAddNewRow = False
        Me.dtgUsers.MasterTemplate.AllowColumnChooser = False
        Me.dtgUsers.MasterTemplate.AllowColumnHeaderContextMenu = False
        Me.dtgUsers.MasterTemplate.AllowDeleteRow = False
        Me.dtgUsers.MasterTemplate.AllowDragToGroup = False
        Me.dtgUsers.MasterTemplate.AllowEditRow = False
        Me.dtgUsers.MasterTemplate.AutoGenerateColumns = False
        Me.dtgUsers.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "usu_id"
        GridViewTextBoxColumn1.HeaderText = "usu_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "usu_id"
        GridViewTextBoxColumn2.FieldName = "usu_name"
        GridViewTextBoxColumn2.HeaderText = "Nombre"
        GridViewTextBoxColumn2.Name = "usu_name"
        GridViewTextBoxColumn2.Width = 200
        GridViewTextBoxColumn3.FieldName = "usu_login"
        GridViewTextBoxColumn3.HeaderText = "Usuario"
        GridViewTextBoxColumn3.Name = "usu_login"
        GridViewTextBoxColumn3.Width = 200
        Me.dtgUsers.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3})
        Me.dtgUsers.MasterTemplate.EnableFiltering = True
        Me.dtgUsers.MasterTemplate.ShowFilteringRow = False
        Me.dtgUsers.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgUsers.Name = "dtgUsers"
        Me.dtgUsers.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.None
        Me.dtgUsers.ShowGroupPanel = False
        Me.dtgUsers.Size = New System.Drawing.Size(400, 224)
        Me.dtgUsers.TabIndex = 5
        '
        'FrmProveedorSearch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(425, 275)
        Me.Controls.Add(Me.dtgUsers)
        Me.Controls.Add(Me.txtBusqueda)
        Me.Name = "FrmProveedorSearch"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Search"
        CType(Me.txtBusqueda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgUsers.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgUsers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtBusqueda As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents dtgUsers As Telerik.WinControls.UI.RadGridView
End Class

