<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmArchitecture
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
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.dtgDatos = New Telerik.WinControls.UI.RadGridView()
        Me.txtArquitectura = New Telerik.WinControls.UI.RadTextBox()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.dtgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgDatos.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtArquitectura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadGroupBox1.Controls.Add(Me.dtgDatos)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(12, 43)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(236, 197)
        Me.RadGroupBox1.TabIndex = 0
        '
        'dtgDatos
        '
        Me.dtgDatos.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically
        Me.dtgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgDatos.EnableFastScrolling = True
        Me.dtgDatos.Location = New System.Drawing.Point(2, 18)
        '
        'dtgDatos
        '
        Me.dtgDatos.MasterTemplate.AllowAddNewRow = False
        Me.dtgDatos.MasterTemplate.AllowColumnChooser = False
        Me.dtgDatos.MasterTemplate.AllowColumnHeaderContextMenu = False
        Me.dtgDatos.MasterTemplate.AllowDeleteRow = False
        Me.dtgDatos.MasterTemplate.AllowEditRow = False
        Me.dtgDatos.MasterTemplate.AutoGenerateColumns = False
        Me.dtgDatos.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "arc_id"
        GridViewTextBoxColumn1.HeaderText = "arc_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "arc_id"
        GridViewTextBoxColumn2.FieldName = "arc_name"
        GridViewTextBoxColumn2.HeaderText = "Nombre"
        GridViewTextBoxColumn2.Name = "arc_name"
        GridViewTextBoxColumn2.Width = 231
        Me.dtgDatos.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2})
        Me.dtgDatos.MasterTemplate.EnableFiltering = True
        Me.dtgDatos.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgDatos.Name = "dtgDatos"
        Me.dtgDatos.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.None
        Me.dtgDatos.ShowGroupPanel = False
        Me.dtgDatos.Size = New System.Drawing.Size(232, 177)
        Me.dtgDatos.TabIndex = 1
        '
        'txtArquitectura
        '
        Me.txtArquitectura.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtArquitectura.Location = New System.Drawing.Point(12, 14)
        Me.txtArquitectura.Name = "txtArquitectura"
        Me.txtArquitectura.Size = New System.Drawing.Size(140, 20)
        Me.txtArquitectura.TabIndex = 1
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.save16x16
        Me.btnOk.Location = New System.Drawing.Point(158, 14)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(63, 20)
        Me.btnOk.TabIndex = 3
        Me.btnOk.Text = "Grabar"
        Me.btnOk.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'FrmArchitecture
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(260, 249)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.txtArquitectura)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(268, 279)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(268, 279)
        Me.Name = "FrmArchitecture"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(268, 279)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Arquitectura"
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        CType(Me.dtgDatos.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtArquitectura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents txtArquitectura As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents dtgDatos As Telerik.WinControls.UI.RadGridView
End Class

