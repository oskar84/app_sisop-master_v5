<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSistemOperative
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
        Dim GridViewTextBoxColumn17 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn18 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn19 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn20 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn21 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn22 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn23 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn24 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Me.txtSistemaop = New Telerik.WinControls.UI.RadTextBox()
        Me.cmbArchitecture = New Telerik.WinControls.UI.RadDropDownList()
        Me.rpvDepartamento = New Telerik.WinControls.UI.RadPageView()
        Me.rpListado = New Telerik.WinControls.UI.RadPageViewPage()
        Me.dtgDatos = New Telerik.WinControls.UI.RadGridView()
        Me.rpNuevo = New Telerik.WinControls.UI.RadPageViewPage()
        Me.RadGroupBox2 = New Telerik.WinControls.UI.RadGroupBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadGroupBox3 = New Telerik.WinControls.UI.RadGroupBox()
        Me.chkConsole = New Telerik.WinControls.UI.RadRadioButton()
        Me.chkTerminal = New Telerik.WinControls.UI.RadRadioButton()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.chksftp = New Telerik.WinControls.UI.RadRadioButton()
        Me.chkFileshare = New Telerik.WinControls.UI.RadRadioButton()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnCanc = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        CType(Me.txtSistemaop, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbArchitecture, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rpvDepartamento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.rpvDepartamento.SuspendLayout()
        Me.rpListado.SuspendLayout()
        CType(Me.dtgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgDatos.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.rpNuevo.SuspendLayout()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox2.SuspendLayout()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox3.SuspendLayout()
        CType(Me.chkConsole, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkTerminal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.chksftp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkFileshare, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCanc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSistemaop
        '
        Me.txtSistemaop.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSistemaop.Location = New System.Drawing.Point(43, 53)
        Me.txtSistemaop.Name = "txtSistemaop"
        Me.txtSistemaop.NullText = "Nombre"
        Me.txtSistemaop.Size = New System.Drawing.Size(177, 20)
        Me.txtSistemaop.TabIndex = 1
        '
        'cmbArchitecture
        '
        Me.cmbArchitecture.Location = New System.Drawing.Point(43, 103)
        Me.cmbArchitecture.Name = "cmbArchitecture"
        Me.cmbArchitecture.NullText = "Arquitectura"
        Me.cmbArchitecture.Size = New System.Drawing.Size(177, 20)
        Me.cmbArchitecture.TabIndex = 4
        '
        'rpvDepartamento
        '
        Me.rpvDepartamento.Controls.Add(Me.rpListado)
        Me.rpvDepartamento.Controls.Add(Me.rpNuevo)
        Me.rpvDepartamento.ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.Individual
        Me.rpvDepartamento.Location = New System.Drawing.Point(4, 5)
        Me.rpvDepartamento.Name = "rpvDepartamento"
        Me.rpvDepartamento.SelectedPage = Me.rpListado
        Me.rpvDepartamento.Size = New System.Drawing.Size(501, 274)
        Me.rpvDepartamento.TabIndex = 5
        CType(Me.rpvDepartamento.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        CType(Me.rpvDepartamento.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemFitMode = Telerik.WinControls.UI.StripViewItemFitMode.None
        CType(Me.rpvDepartamento.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemDragMode = Telerik.WinControls.UI.PageViewItemDragMode.None
        CType(Me.rpvDepartamento.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.Individual
        '
        'rpListado
        '
        Me.rpListado.Controls.Add(Me.dtgDatos)
        Me.rpListado.ItemSize = New System.Drawing.SizeF(52.0!, 28.0!)
        Me.rpListado.Location = New System.Drawing.Point(10, 37)
        Me.rpListado.Name = "rpListado"
        Me.rpListado.Size = New System.Drawing.Size(480, 226)
        Me.rpListado.Text = "Listado"
        '
        'dtgDatos
        '
        Me.dtgDatos.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically
        Me.dtgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgDatos.EnableFastScrolling = True
        Me.dtgDatos.Location = New System.Drawing.Point(0, 0)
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
        GridViewTextBoxColumn17.FieldName = "osys_id"
        GridViewTextBoxColumn17.HeaderText = "osys_id"
        GridViewTextBoxColumn17.IsVisible = False
        GridViewTextBoxColumn17.Name = "osys_id"
        GridViewTextBoxColumn17.Width = 231
        GridViewTextBoxColumn18.FieldName = "osys_name"
        GridViewTextBoxColumn18.HeaderText = "Nombre"
        GridViewTextBoxColumn18.Name = "osys_name"
        GridViewTextBoxColumn18.Width = 262
        GridViewTextBoxColumn19.FieldName = "arc_id"
        GridViewTextBoxColumn19.HeaderText = "arc_id"
        GridViewTextBoxColumn19.IsVisible = False
        GridViewTextBoxColumn19.Name = "arc_id"
        GridViewTextBoxColumn19.Width = 41
        GridViewTextBoxColumn20.FieldName = "arc_name"
        GridViewTextBoxColumn20.HeaderText = "Arquitectura"
        GridViewTextBoxColumn20.Name = "arc_name"
        GridViewTextBoxColumn20.Width = 218
        GridViewTextBoxColumn21.FieldName = "osys_rdesktop"
        GridViewTextBoxColumn21.HeaderText = "osys_rdesktop"
        GridViewTextBoxColumn21.IsVisible = False
        GridViewTextBoxColumn21.Name = "osys_rdesktop"
        GridViewTextBoxColumn21.Width = 34
        GridViewTextBoxColumn22.FieldName = "osys_fileshare"
        GridViewTextBoxColumn22.HeaderText = "osys_fileshare"
        GridViewTextBoxColumn22.IsVisible = False
        GridViewTextBoxColumn22.Name = "osys_fileshare"
        GridViewTextBoxColumn22.Width = 40
        GridViewTextBoxColumn23.FieldName = "osys_terminal"
        GridViewTextBoxColumn23.HeaderText = "osys_terminal"
        GridViewTextBoxColumn23.IsVisible = False
        GridViewTextBoxColumn23.Name = "osys_terminal"
        GridViewTextBoxColumn23.Width = 49
        GridViewTextBoxColumn24.FieldName = "osys_sftp"
        GridViewTextBoxColumn24.HeaderText = "osys_sftp"
        GridViewTextBoxColumn24.IsVisible = False
        GridViewTextBoxColumn24.Name = "osys_sftp"
        GridViewTextBoxColumn24.Width = 58
        Me.dtgDatos.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn17, GridViewTextBoxColumn18, GridViewTextBoxColumn19, GridViewTextBoxColumn20, GridViewTextBoxColumn21, GridViewTextBoxColumn22, GridViewTextBoxColumn23, GridViewTextBoxColumn24})
        Me.dtgDatos.MasterTemplate.EnableFiltering = True
        Me.dtgDatos.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgDatos.Name = "dtgDatos"
        Me.dtgDatos.NewRowEnterKeyMode = Telerik.WinControls.UI.RadGridViewNewRowEnterKeyMode.None
        Me.dtgDatos.ShowGroupPanel = False
        Me.dtgDatos.Size = New System.Drawing.Size(480, 226)
        Me.dtgDatos.TabIndex = 2
        '
        'rpNuevo
        '
        Me.rpNuevo.Controls.Add(Me.RadGroupBox2)
        Me.rpNuevo.ItemSize = New System.Drawing.SizeF(49.0!, 28.0!)
        Me.rpNuevo.Location = New System.Drawing.Point(10, 37)
        Me.rpNuevo.Name = "rpNuevo"
        Me.rpNuevo.Size = New System.Drawing.Size(480, 226)
        Me.rpNuevo.Text = "Nuevo"
        '
        'RadGroupBox2
        '
        Me.RadGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox2.Controls.Add(Me.RadLabel3)
        Me.RadGroupBox2.Controls.Add(Me.RadGroupBox3)
        Me.RadGroupBox2.Controls.Add(Me.RadGroupBox1)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel2)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel1)
        Me.RadGroupBox2.Controls.Add(Me.btnCanc)
        Me.RadGroupBox2.Controls.Add(Me.cmbArchitecture)
        Me.RadGroupBox2.Controls.Add(Me.btnOk)
        Me.RadGroupBox2.Controls.Add(Me.txtSistemaop)
        Me.RadGroupBox2.HeaderText = "Nuevo"
        Me.RadGroupBox2.Location = New System.Drawing.Point(3, 3)
        Me.RadGroupBox2.Name = "RadGroupBox2"
        Me.RadGroupBox2.Size = New System.Drawing.Size(474, 220)
        Me.RadGroupBox2.TabIndex = 15
        Me.RadGroupBox2.Text = "Nuevo"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(295, 29)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(85, 18)
        Me.RadLabel3.TabIndex = 19
        Me.RadLabel3.Text = "Tipo de accesos"
        '
        'RadGroupBox3
        '
        Me.RadGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox3.Controls.Add(Me.chkConsole)
        Me.RadGroupBox3.Controls.Add(Me.chkTerminal)
        Me.RadGroupBox3.HeaderText = ""
        Me.RadGroupBox3.Location = New System.Drawing.Point(244, 103)
        Me.RadGroupBox3.Name = "RadGroupBox3"
        Me.RadGroupBox3.Size = New System.Drawing.Size(187, 27)
        Me.RadGroupBox3.TabIndex = 18
        '
        'chkConsole
        '
        Me.chkConsole.Location = New System.Drawing.Point(113, 4)
        Me.chkConsole.Name = "chkConsole"
        Me.chkConsole.Size = New System.Drawing.Size(60, 18)
        Me.chkConsole.TabIndex = 1
        Me.chkConsole.Text = "Console"
        '
        'chkTerminal
        '
        Me.chkTerminal.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTerminal.Location = New System.Drawing.Point(30, 4)
        Me.chkTerminal.Name = "chkTerminal"
        Me.chkTerminal.Size = New System.Drawing.Size(63, 18)
        Me.chkTerminal.TabIndex = 0
        Me.chkTerminal.TabStop = True
        Me.chkTerminal.Text = "Terminal"
        Me.chkTerminal.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.chksftp)
        Me.RadGroupBox1.Controls.Add(Me.chkFileshare)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(244, 53)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(187, 27)
        Me.RadGroupBox1.TabIndex = 17
        '
        'chksftp
        '
        Me.chksftp.Location = New System.Drawing.Point(113, 4)
        Me.chksftp.Name = "chksftp"
        Me.chksftp.Size = New System.Drawing.Size(44, 18)
        Me.chksftp.TabIndex = 1
        Me.chksftp.Text = "SFTP"
        '
        'chkFileshare
        '
        Me.chkFileshare.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkFileshare.Location = New System.Drawing.Point(30, 4)
        Me.chkFileshare.Name = "chkFileshare"
        Me.chkFileshare.Size = New System.Drawing.Size(68, 18)
        Me.chkFileshare.TabIndex = 0
        Me.chkFileshare.TabStop = True
        Me.chkFileshare.Text = "File Share"
        Me.chkFileshare.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(43, 84)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(71, 18)
        Me.RadLabel2.TabIndex = 16
        Me.RadLabel2.Text = "Arquitectura:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(43, 33)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(50, 18)
        Me.RadLabel1.TabIndex = 15
        Me.RadLabel1.Text = "Nombre:"
        '
        'btnCanc
        '
        Me.btnCanc.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCanc.Location = New System.Drawing.Point(258, 173)
        Me.btnCanc.Name = "btnCanc"
        Me.btnCanc.Size = New System.Drawing.Size(79, 25)
        Me.btnCanc.TabIndex = 14
        Me.btnCanc.Text = "Cancelar"
        Me.btnCanc.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCanc.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(138, 173)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 13
        Me.btnOk.Text = "Grabar"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'frmSistemOperative
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(509, 281)
        Me.Controls.Add(Me.rpvDepartamento)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSistemOperative"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(0, 0)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema Operativo"
        CType(Me.txtSistemaop, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbArchitecture, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rpvDepartamento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.rpvDepartamento.ResumeLayout(False)
        Me.rpListado.ResumeLayout(False)
        CType(Me.dtgDatos.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.rpNuevo.ResumeLayout(False)
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox2.ResumeLayout(False)
        Me.RadGroupBox2.PerformLayout()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox3.ResumeLayout(False)
        Me.RadGroupBox3.PerformLayout()
        CType(Me.chkConsole, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkTerminal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.chksftp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkFileshare, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCanc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtSistemaop As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents cmbArchitecture As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents rpvDepartamento As Telerik.WinControls.UI.RadPageView
    Friend WithEvents rpListado As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents rpNuevo As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadGroupBox2 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents btnCanc As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents dtgDatos As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents chksftp As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents chkFileshare As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents RadGroupBox3 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents chkConsole As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents chkTerminal As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
End Class

