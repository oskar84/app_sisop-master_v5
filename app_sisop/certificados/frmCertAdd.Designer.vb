<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCertAdd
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
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.txtURL = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.cmdTypeCert = New Telerik.WinControls.UI.RadDropDownList()
        Me.dtgDetalle = New Telerik.WinControls.UI.RadGridView()
        Me.btnDelete = New Telerik.WinControls.UI.RadButton()
        Me.dtEnd = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtCreate = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.btnServer = New Telerik.WinControls.UI.RadButton()
        Me.btnCargaInfo = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblError = New Telerik.WinControls.UI.RadLabelElement()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtURL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.cmdTypeCert, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgDetalle.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnDelete, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtCreate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnServer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCargaInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(208, 316)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(89, 316)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 10
        Me.btnOk.Text = "Grabar"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'txtURL
        '
        Me.txtURL.Location = New System.Drawing.Point(112, 17)
        Me.txtURL.MaxLength = 50
        Me.txtURL.Name = "txtURL"
        Me.txtURL.NullText = "URL"
        Me.txtURL.Size = New System.Drawing.Size(198, 20)
        Me.txtURL.TabIndex = 0
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(77, 17)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(29, 18)
        Me.RadLabel1.TabIndex = 14
        Me.RadLabel1.Text = "URL:"
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.cmdTypeCert)
        Me.RadGroupBox1.Controls.Add(Me.dtgDetalle)
        Me.RadGroupBox1.Controls.Add(Me.btnDelete)
        Me.RadGroupBox1.Controls.Add(Me.dtEnd)
        Me.RadGroupBox1.Controls.Add(Me.dtCreate)
        Me.RadGroupBox1.Controls.Add(Me.btnServer)
        Me.RadGroupBox1.Controls.Add(Me.btnCargaInfo)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel5)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel3)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel2)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel1)
        Me.RadGroupBox1.Controls.Add(Me.btnCancel)
        Me.RadGroupBox1.Controls.Add(Me.txtURL)
        Me.RadGroupBox1.Controls.Add(Me.btnOk)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(377, 358)
        Me.RadGroupBox1.TabIndex = 15
        '
        'cmdTypeCert
        '
        Me.cmdTypeCert.Location = New System.Drawing.Point(112, 93)
        Me.cmdTypeCert.Name = "cmdTypeCert"
        Me.cmdTypeCert.Size = New System.Drawing.Size(198, 20)
        Me.cmdTypeCert.TabIndex = 25
        '
        'dtgDetalle
        '
        Me.dtgDetalle.AutoSizeRows = True
        Me.dtgDetalle.Location = New System.Drawing.Point(5, 177)
        '
        'dtgDetalle
        '
        Me.dtgDetalle.MasterTemplate.AllowAddNewRow = False
        Me.dtgDetalle.MasterTemplate.AllowDeleteRow = False
        Me.dtgDetalle.MasterTemplate.AllowDragToGroup = False
        Me.dtgDetalle.MasterTemplate.AllowEditRow = False
        Me.dtgDetalle.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "srv_id"
        GridViewTextBoxColumn1.HeaderText = "srv_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "srv_id"
        GridViewTextBoxColumn1.Width = 454
        GridViewTextBoxColumn2.FieldName = "srv_name"
        GridViewTextBoxColumn2.HeaderText = "Servidor"
        GridViewTextBoxColumn2.Name = "srv_name"
        GridViewTextBoxColumn2.Width = 99
        GridViewTextBoxColumn3.FieldName = "net_ip"
        GridViewTextBoxColumn3.HeaderText = "IP"
        GridViewTextBoxColumn3.Name = "net_ip"
        GridViewTextBoxColumn3.Width = 129
        GridViewTextBoxColumn4.FieldName = "net_nat"
        GridViewTextBoxColumn4.HeaderText = "NAT"
        GridViewTextBoxColumn4.Name = "net_nat"
        GridViewTextBoxColumn4.Width = 140
        Me.dtgDetalle.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3, GridViewTextBoxColumn4})
        Me.dtgDetalle.MasterTemplate.EnableGrouping = False
        Me.dtgDetalle.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgDetalle.Name = "dtgDetalle"
        Me.dtgDetalle.Size = New System.Drawing.Size(367, 133)
        Me.dtgDetalle.TabIndex = 23
        Me.dtgDetalle.Text = "RadGridView1"
        Me.dtgDetalle.ThemeName = "TelerikMetroBlue"
        '
        'btnDelete
        '
        Me.btnDelete.DisplayStyle = Telerik.WinControls.DisplayStyle.Image
        Me.btnDelete.Image = Global.Erp.My.Resources.Resources.server_network_delete16x16
        Me.btnDelete.Location = New System.Drawing.Point(35, 153)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(20, 20)
        Me.btnDelete.TabIndex = 24
        Me.btnDelete.Text = "..."
        Me.btnDelete.ThemeName = "TelerikMetroBlue"
        '
        'dtEnd
        '
        Me.dtEnd.CustomFormat = "dd/MM/yyyy HH:mm:ss"
        Me.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtEnd.Location = New System.Drawing.Point(112, 69)
        Me.dtEnd.Name = "dtEnd"
        Me.dtEnd.Size = New System.Drawing.Size(198, 20)
        Me.dtEnd.TabIndex = 3
        Me.dtEnd.TabStop = False
        Me.dtEnd.Text = "12/07/2016 15:46:25"
        Me.dtEnd.Value = New Date(2016, 7, 12, 15, 46, 25, 591)
        '
        'dtCreate
        '
        Me.dtCreate.CustomFormat = "dd/MM/yyyy HH:mm:ss"
        Me.dtCreate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtCreate.Location = New System.Drawing.Point(112, 43)
        Me.dtCreate.Name = "dtCreate"
        Me.dtCreate.Size = New System.Drawing.Size(198, 20)
        Me.dtCreate.TabIndex = 2
        Me.dtCreate.TabStop = False
        Me.dtCreate.Text = "12/07/2016 15:46:25"
        Me.dtCreate.Value = New Date(2016, 7, 12, 15, 46, 25, 591)
        '
        'btnServer
        '
        Me.btnServer.DisplayStyle = Telerik.WinControls.DisplayStyle.Image
        Me.btnServer.Image = Global.Erp.My.Resources.Resources.server_add16x16
        Me.btnServer.Location = New System.Drawing.Point(9, 153)
        Me.btnServer.Name = "btnServer"
        Me.btnServer.Size = New System.Drawing.Size(20, 20)
        Me.btnServer.TabIndex = 7
        Me.btnServer.Text = "..."
        Me.btnServer.ThemeName = "TelerikMetroBlue"
        '
        'btnCargaInfo
        '
        Me.btnCargaInfo.DisplayStyle = Telerik.WinControls.DisplayStyle.Image
        Me.btnCargaInfo.Image = Global.Erp.My.Resources.Resources.refresh_update20x20
        Me.btnCargaInfo.Location = New System.Drawing.Point(316, 15)
        Me.btnCargaInfo.Name = "btnCargaInfo"
        Me.btnCargaInfo.Size = New System.Drawing.Size(25, 25)
        Me.btnCargaInfo.TabIndex = 1
        Me.btnCargaInfo.Text = "CargarInfo"
        Me.btnCargaInfo.ThemeName = "TelerikMetroBlue"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(75, 96)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel5.TabIndex = 22
        Me.RadLabel5.Text = "Tipo:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(35, 69)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(71, 18)
        Me.RadLabel3.TabIndex = 18
        Me.RadLabel3.Text = "Vencimiento:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(54, 43)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(52, 18)
        Me.RadLabel2.TabIndex = 16
        Me.RadLabel2.Text = "Creación:"
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.lblError})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 376)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(409, 24)
        Me.RadStatusStrip1.TabIndex = 16
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        '
        'lblError
        '
        Me.lblError.Name = "lblError"
        Me.RadStatusStrip1.SetSpring(Me.lblError, False)
        Me.lblError.Text = ""
        Me.lblError.TextWrap = True
        Me.lblError.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'FrmCertAdd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(409, 400)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCertAdd"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Agregar nuevo certificado"
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtURL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.cmdTypeCert, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgDetalle.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnDelete, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtCreate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnServer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCargaInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtURL As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnCargaInfo As Telerik.WinControls.UI.RadButton
    Friend WithEvents dtCreate As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtEnd As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents btnServer As Telerik.WinControls.UI.RadButton
    Friend WithEvents dtgDetalle As Telerik.WinControls.UI.RadGridView
    Friend WithEvents btnDelete As Telerik.WinControls.UI.RadButton
    Friend WithEvents cmdTypeCert As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents lblError As Telerik.WinControls.UI.RadLabelElement
End Class

