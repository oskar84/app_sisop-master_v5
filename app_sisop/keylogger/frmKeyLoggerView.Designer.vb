<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmKeyLoggerView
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
        Me.components = New System.ComponentModel.Container()
        Dim GridViewTextBoxColumn1 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn2 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmKeyLoggerView))
        Me.tmLive = New System.Windows.Forms.Timer(Me.components)
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.btnRealTime = New Telerik.WinControls.UI.RadToggleButtonElement()
        Me.dtgKey = New Telerik.WinControls.UI.RadGridView()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpEnd = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtpStart = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.txtMotivo = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtProveedor = New Telerik.WinControls.UI.RadTextBox()
        Me.txtUser = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgKey.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpStart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMotivo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProveedor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tmLive
        '
        Me.tmLive.Interval = 15000
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnRealTime})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 389)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(752, 24)
        Me.RadStatusStrip1.TabIndex = 2
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        '
        'btnRealTime
        '
        Me.btnRealTime.AccessibleDescription = "RadToggleButtonElement1"
        Me.btnRealTime.AccessibleName = "RadToggleButtonElement1"
        Me.btnRealTime.AutoSize = False
        Me.btnRealTime.Bounds = New System.Drawing.Rectangle(1, 0, 90, 18)
        Me.btnRealTime.Image = Global.Erp.My.Resources.Resources.clock_delete16x16
        Me.btnRealTime.Name = "btnRealTime"
        Me.btnRealTime.ReadOnly = False
        Me.RadStatusStrip1.SetSpring(Me.btnRealTime, False)
        Me.btnRealTime.Text = "Tiempo Real"
        Me.btnRealTime.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRealTime.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'dtgKey
        '
        Me.dtgKey.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtgKey.AutoSizeRows = True
        Me.dtgKey.BeginEditMode = Telerik.WinControls.RadGridViewBeginEditMode.BeginEditProgrammatically
        Me.dtgKey.Location = New System.Drawing.Point(12, 58)
        '
        'dtgKey
        '
        Me.dtgKey.MasterTemplate.AllowAddNewRow = False
        Me.dtgKey.MasterTemplate.AllowCellContextMenu = False
        Me.dtgKey.MasterTemplate.AllowColumnChooser = False
        Me.dtgKey.MasterTemplate.AllowColumnHeaderContextMenu = False
        Me.dtgKey.MasterTemplate.AllowColumnReorder = False
        Me.dtgKey.MasterTemplate.AllowColumnResize = False
        Me.dtgKey.MasterTemplate.AllowDeleteRow = False
        Me.dtgKey.MasterTemplate.AllowDragToGroup = False
        Me.dtgKey.MasterTemplate.AllowEditRow = False
        Me.dtgKey.MasterTemplate.AllowRowResize = False
        Me.dtgKey.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "keyl_id"
        GridViewTextBoxColumn1.HeaderText = "keyl_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Multiline = True
        GridViewTextBoxColumn1.Name = "keyl_id"
        GridViewTextBoxColumn1.ReadOnly = True
        GridViewTextBoxColumn1.WrapText = True
        GridViewTextBoxColumn2.FieldName = "keyl_key"
        GridViewTextBoxColumn2.HeaderText = "keyl_key"
        GridViewTextBoxColumn2.Multiline = True
        GridViewTextBoxColumn2.Name = "keyl_key"
        GridViewTextBoxColumn2.ReadOnly = True
        GridViewTextBoxColumn2.Width = 727
        GridViewTextBoxColumn2.WrapText = True
        Me.dtgKey.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2})
        Me.dtgKey.MasterTemplate.EnableFiltering = True
        Me.dtgKey.MasterTemplate.EnableGrouping = False
        Me.dtgKey.MasterTemplate.ShowColumnHeaders = False
        Me.dtgKey.MasterTemplate.ShowFilteringRow = False
        Me.dtgKey.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgKey.Name = "dtgKey"
        Me.dtgKey.ShowGroupPanel = False
        Me.dtgKey.Size = New System.Drawing.Size(728, 325)
        Me.dtgKey.TabIndex = 3
        Me.dtgKey.Text = "RadGridView1"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(300, 12)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(42, 18)
        Me.RadLabel4.TabIndex = 16
        Me.RadLabel4.Text = "Motivo"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(156, 12)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(29, 18)
        Me.RadLabel3.TabIndex = 15
        Me.RadLabel3.Text = "Final"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(12, 12)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(33, 18)
        Me.RadLabel2.TabIndex = 14
        Me.RadLabel2.Text = "Inicio"
        '
        'dtpEnd
        '
        Me.dtpEnd.CustomFormat = "dd/MM/yyyy HH:mm:ss"
        Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEnd.Location = New System.Drawing.Point(156, 30)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.ReadOnly = True
        Me.dtpEnd.Size = New System.Drawing.Size(130, 20)
        Me.dtpEnd.TabIndex = 12
        Me.dtpEnd.TabStop = False
        Me.dtpEnd.Text = "25/05/2015 14:09:21"
        Me.dtpEnd.Value = New Date(2015, 5, 25, 14, 9, 21, 908)
        '
        'dtpStart
        '
        Me.dtpStart.CustomFormat = "dd/MM/yyyy HH:mm:ss"
        Me.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStart.Location = New System.Drawing.Point(12, 30)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.ReadOnly = True
        Me.dtpStart.Size = New System.Drawing.Size(130, 20)
        Me.dtpStart.TabIndex = 11
        Me.dtpStart.TabStop = False
        Me.dtpStart.Text = "25/05/2015 18:03:00"
        Me.dtpStart.Value = New Date(2015, 5, 25, 18, 3, 0, 0)
        '
        'txtMotivo
        '
        Me.txtMotivo.Location = New System.Drawing.Point(300, 30)
        Me.txtMotivo.MaxLength = 200
        Me.txtMotivo.Name = "txtMotivo"
        Me.txtMotivo.NullText = "Motivo"
        Me.txtMotivo.ReadOnly = True
        Me.txtMotivo.Size = New System.Drawing.Size(200, 20)
        Me.txtMotivo.TabIndex = 13
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(634, 10)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(60, 18)
        Me.RadLabel6.TabIndex = 20
        Me.RadLabel6.Text = "Proveedor:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(514, 10)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(47, 18)
        Me.RadLabel5.TabIndex = 19
        Me.RadLabel5.Text = "Usuario:"
        '
        'txtProveedor
        '
        Me.txtProveedor.Location = New System.Drawing.Point(634, 30)
        Me.txtProveedor.Name = "txtProveedor"
        Me.txtProveedor.NullText = "Proveedor"
        Me.txtProveedor.ReadOnly = True
        Me.txtProveedor.Size = New System.Drawing.Size(106, 20)
        Me.txtProveedor.TabIndex = 18
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(514, 30)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.NullText = "Usuario"
        Me.txtUser.ReadOnly = True
        Me.txtUser.Size = New System.Drawing.Size(106, 20)
        Me.txtUser.TabIndex = 17
        '
        'FrmKeyLoggerView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(752, 413)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.txtProveedor)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.dtpEnd)
        Me.Controls.Add(Me.dtpStart)
        Me.Controls.Add(Me.txtMotivo)
        Me.Controls.Add(Me.dtgKey)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "FrmKeyLoggerView"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.Text = "Key Logger View"
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgKey.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpStart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMotivo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProveedor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents tmLive As System.Windows.Forms.Timer
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents btnRealTime As Telerik.WinControls.UI.RadToggleButtonElement
    Friend WithEvents dtgKey As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtpEnd As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtpStart As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents txtMotivo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtProveedor As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtUser As Telerik.WinControls.UI.RadTextBox
End Class

