<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCert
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
        Dim GridViewCommandColumn1 As Telerik.WinControls.UI.GridViewCommandColumn = New Telerik.WinControls.UI.GridViewCommandColumn()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnAddCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnEditCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnDeleteCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton1 = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.dtgCertificate = New Telerik.WinControls.UI.RadGridView()
        Me.cmbTypeCert = New Telerik.WinControls.UI.RadDropDownList()
        Me.txtURL = New Telerik.WinControls.UI.RadTextBox()
        Me.dtpInicio = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtpFinal = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.btnClean = New Telerik.WinControls.UI.RadButton()
        Me.btnBuscar = New Telerik.WinControls.UI.RadButton()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.dtgCertificate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgCertificate.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbTypeCert, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtURL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpInicio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFinal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnClean, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnBuscar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.DragSize = New System.Drawing.Size(8, 8)
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(925, 30)
        Me.RadCommandBar1.TabIndex = 2
        Me.RadCommandBar1.Text = "RadCommandBar1"
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnAddCert, Me.btnEditCert, Me.btnDeleteCert, Me.CommandBarButton1})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'btnAddCert
        '
        Me.btnAddCert.AccessibleDescription = "CommandBarButton1"
        Me.btnAddCert.AccessibleName = "CommandBarButton1"
        Me.btnAddCert.DisplayName = "CommandBarButton1"
        Me.btnAddCert.Image = Global.Erp.My.Resources.Resources.certificate_add16x16
        Me.btnAddCert.Name = "btnAddCert"
        Me.btnAddCert.Text = ""
        '
        'btnEditCert
        '
        Me.btnEditCert.DisplayName = "CommandBarButton2"
        Me.btnEditCert.Image = Global.Erp.My.Resources.Resources.certificate_edit16x16
        Me.btnEditCert.Name = "btnEditCert"
        Me.btnEditCert.Text = "CommandBarButton2"
        '
        'btnDeleteCert
        '
        Me.btnDeleteCert.DisplayName = "CommandBarButton3"
        Me.btnDeleteCert.Image = Global.Erp.My.Resources.Resources.certificate_delete16x16
        Me.btnDeleteCert.Name = "btnDeleteCert"
        Me.btnDeleteCert.Text = "CommandBarButton3"
        '
        'CommandBarButton1
        '
        Me.CommandBarButton1.DisplayName = "CommandBarButton1"
        Me.CommandBarButton1.Image = Global.Erp.My.Resources.Resources.print
        Me.CommandBarButton1.Name = "CommandBarButton1"
        Me.CommandBarButton1.Text = "Imprimir"
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadGroupBox1.Controls.Add(Me.dtgCertificate)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(15, 85)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(900, 340)
        Me.RadGroupBox1.TabIndex = 3
        '
        'dtgCertificate
        '
        Me.dtgCertificate.AllowDrop = True
        Me.dtgCertificate.AutoSizeRows = True
        Me.dtgCertificate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgCertificate.Location = New System.Drawing.Point(2, 18)
        '
        '
        '
        Me.dtgCertificate.MasterTemplate.AllowAddNewRow = False
        Me.dtgCertificate.MasterTemplate.AllowDeleteRow = False
        Me.dtgCertificate.MasterTemplate.AllowDragToGroup = False
        Me.dtgCertificate.MasterTemplate.AllowEditRow = False
        Me.dtgCertificate.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "cert_id"
        GridViewTextBoxColumn1.HeaderText = "cert_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "cert_id"
        GridViewTextBoxColumn1.Width = 687
        GridViewTextBoxColumn2.FieldName = "cert_url"
        GridViewTextBoxColumn2.HeaderText = "URL"
        GridViewTextBoxColumn2.Name = "cert_url"
        GridViewTextBoxColumn2.Width = 199
        GridViewTextBoxColumn3.FieldName = "catd_value"
        GridViewTextBoxColumn3.HeaderText = "Tipo Certificado"
        GridViewTextBoxColumn3.Name = "catd_value"
        GridViewTextBoxColumn3.Width = 209
        GridViewTextBoxColumn4.FieldName = "cert_datecreate"
        GridViewTextBoxColumn4.HeaderText = "Fecha Creación"
        GridViewTextBoxColumn4.Name = "cert_datecreate"
        GridViewTextBoxColumn4.Width = 219
        GridViewTextBoxColumn5.FieldName = "cert_dateexpired"
        GridViewTextBoxColumn5.HeaderText = "Fecha Expira"
        GridViewTextBoxColumn5.Name = "cert_dateexpired"
        GridViewTextBoxColumn5.Width = 252
        GridViewTextBoxColumn6.FieldName = "catd_id"
        GridViewTextBoxColumn6.HeaderText = "catd_id"
        GridViewTextBoxColumn6.IsVisible = False
        GridViewTextBoxColumn6.Name = "catd_id"
        GridViewTextBoxColumn6.Width = 194
        GridViewCommandColumn1.AllowReorder = False
        GridViewCommandColumn1.AllowSort = False
        GridViewCommandColumn1.HeaderText = "Actualizar"
        GridViewCommandColumn1.Image = Global.Erp.My.Resources.Resources.refresh_update
        GridViewCommandColumn1.MaxWidth = 20
        GridViewCommandColumn1.MinWidth = 20
        GridViewCommandColumn1.Name = "btnActualizar"
        GridViewCommandColumn1.Width = 20
        Me.dtgCertificate.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3, GridViewTextBoxColumn4, GridViewTextBoxColumn5, GridViewTextBoxColumn6, GridViewCommandColumn1})
        Me.dtgCertificate.MasterTemplate.EnableGrouping = False
        Me.dtgCertificate.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgCertificate.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.dtgCertificate.Name = "dtgCertificate"
        Me.dtgCertificate.Size = New System.Drawing.Size(896, 320)
        Me.dtgCertificate.TabIndex = 2
        Me.dtgCertificate.Text = "RadGridView1"
        '
        'cmbTypeCert
        '
        Me.cmbTypeCert.Location = New System.Drawing.Point(216, 59)
        Me.cmbTypeCert.Name = "cmbTypeCert"
        Me.cmbTypeCert.Size = New System.Drawing.Size(137, 20)
        Me.cmbTypeCert.TabIndex = 1
        '
        'txtURL
        '
        Me.txtURL.Location = New System.Drawing.Point(15, 59)
        Me.txtURL.Name = "txtURL"
        Me.txtURL.Size = New System.Drawing.Size(172, 20)
        Me.txtURL.TabIndex = 0
        '
        'dtpInicio
        '
        Me.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpInicio.Location = New System.Drawing.Point(382, 59)
        Me.dtpInicio.Name = "dtpInicio"
        Me.dtpInicio.Size = New System.Drawing.Size(91, 20)
        Me.dtpInicio.TabIndex = 2
        Me.dtpInicio.TabStop = False
        Me.dtpInicio.Text = "8/08/2016"
        Me.dtpInicio.Value = New Date(2016, 8, 8, 15, 52, 12, 701)
        '
        'dtpFinal
        '
        Me.dtpFinal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFinal.Location = New System.Drawing.Point(502, 59)
        Me.dtpFinal.Name = "dtpFinal"
        Me.dtpFinal.Size = New System.Drawing.Size(91, 20)
        Me.dtpFinal.TabIndex = 3
        Me.dtpFinal.TabStop = False
        Me.dtpFinal.Text = "8/08/2016"
        Me.dtpFinal.Value = New Date(2016, 8, 8, 15, 52, 12, 701)
        '
        'btnClean
        '
        Me.btnClean.Image = Global.Erp.My.Resources.Resources.delete_button_error16x16
        Me.btnClean.Location = New System.Drawing.Point(687, 59)
        Me.btnClean.Name = "btnClean"
        Me.btnClean.Size = New System.Drawing.Size(64, 20)
        Me.btnClean.TabIndex = 5
        Me.btnClean.Text = "Limpiar"
        Me.btnClean.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnBuscar
        '
        Me.btnBuscar.Image = Global.Erp.My.Resources.Resources.zoom16x16
        Me.btnBuscar.Location = New System.Drawing.Point(617, 59)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(64, 20)
        Me.btnBuscar.TabIndex = 4
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(17, 39)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(26, 18)
        Me.RadLabel1.TabIndex = 9
        Me.RadLabel1.Text = "URL"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(216, 39)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(85, 18)
        Me.RadLabel2.TabIndex = 10
        Me.RadLabel2.Text = "Tipo Certificado"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(382, 39)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(50, 18)
        Me.RadLabel3.TabIndex = 11
        Me.RadLabel3.Text = "Creación"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(502, 39)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(36, 18)
        Me.RadLabel4.TabIndex = 12
        Me.RadLabel4.Text = "Expira"
        '
        'frmCert
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(925, 437)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.btnClean)
        Me.Controls.Add(Me.btnBuscar)
        Me.Controls.Add(Me.dtpFinal)
        Me.Controls.Add(Me.dtpInicio)
        Me.Controls.Add(Me.txtURL)
        Me.Controls.Add(Me.cmbTypeCert)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.KeyPreview = True
        Me.Name = "frmCert"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.Text = "FrmCert"
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        CType(Me.dtgCertificate.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgCertificate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbTypeCert, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtURL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpInicio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFinal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnClean, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnBuscar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnAddCert As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnEditCert As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnDeleteCert As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents dtgCertificate As Telerik.WinControls.UI.RadGridView
    Friend WithEvents cmbTypeCert As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents txtURL As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents dtpInicio As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtpFinal As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents btnClean As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnBuscar As Telerik.WinControls.UI.RadButton
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents CommandBarButton1 As Telerik.WinControls.UI.CommandBarButton
End Class

