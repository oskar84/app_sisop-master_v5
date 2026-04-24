<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddServerProv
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
        Dim GridViewTextBoxColumn3 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn4 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn5 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn6 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn7 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn8 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn9 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn10 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn11 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn12 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn13 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewCommandColumn1 As Telerik.WinControls.UI.GridViewCommandColumn = New Telerik.WinControls.UI.GridViewCommandColumn()
        Me.txtBuscaServer = New Telerik.WinControls.UI.RadTextBox()
        Me.dtgNetwork = New Telerik.WinControls.UI.RadGridView()
        Me.dtgAccount = New Telerik.WinControls.UI.RadGridView()
        Me.dtgServer = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblMensaje = New Telerik.WinControls.UI.RadLabelElement()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.RadTextBox1 = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.txtBuscaServer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgNetwork, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgNetwork.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgAccount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgAccount.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgServer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgServer.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtBuscaServer
        '
        Me.txtBuscaServer.Location = New System.Drawing.Point(4, 13)
        Me.txtBuscaServer.Name = "txtBuscaServer"
        Me.txtBuscaServer.NullText = "Busca Nombre..."
        Me.txtBuscaServer.Size = New System.Drawing.Size(289, 20)
        Me.txtBuscaServer.TabIndex = 0
        '
        'dtgNetwork
        '
        Me.dtgNetwork.AutoSizeRows = True
        Me.dtgNetwork.Location = New System.Drawing.Point(363, 43)
        '
        'dtgNetwork
        '
        Me.dtgNetwork.MasterTemplate.AllowAddNewRow = False
        Me.dtgNetwork.MasterTemplate.AllowDeleteRow = False
        Me.dtgNetwork.MasterTemplate.AllowDragToGroup = False
        Me.dtgNetwork.MasterTemplate.AllowEditRow = False
        Me.dtgNetwork.MasterTemplate.AutoGenerateColumns = False
        Me.dtgNetwork.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.FieldName = "net_id"
        GridViewTextBoxColumn1.HeaderText = "net_id"
        GridViewTextBoxColumn1.IsVisible = False
        GridViewTextBoxColumn1.Name = "net_id"
        GridViewTextBoxColumn2.FieldName = "net_ip"
        GridViewTextBoxColumn2.HeaderText = "IP"
        GridViewTextBoxColumn2.Name = "net_ip"
        GridViewTextBoxColumn2.Width = 116
        GridViewTextBoxColumn3.FieldName = "net_nat"
        GridViewTextBoxColumn3.HeaderText = "NAT"
        GridViewTextBoxColumn3.Name = "net_nat"
        GridViewTextBoxColumn3.Width = 115
        GridViewTextBoxColumn4.FieldName = "net_stat"
        GridViewTextBoxColumn4.HeaderText = "net_stat"
        GridViewTextBoxColumn4.IsVisible = False
        GridViewTextBoxColumn4.Name = "net_stat"
        GridViewTextBoxColumn4.Width = 43
        GridViewTextBoxColumn5.FieldName = "srv_id"
        GridViewTextBoxColumn5.HeaderText = "srv_id"
        GridViewTextBoxColumn5.IsVisible = False
        GridViewTextBoxColumn5.Name = "srv_id"
        Me.dtgNetwork.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3, GridViewTextBoxColumn4, GridViewTextBoxColumn5})
        Me.dtgNetwork.MasterTemplate.EnableGrouping = False
        Me.dtgNetwork.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgNetwork.Name = "dtgNetwork"
        Me.dtgNetwork.Size = New System.Drawing.Size(231, 85)
        Me.dtgNetwork.TabIndex = 1
        Me.dtgNetwork.Text = "RadGridView2"
        '
        'dtgAccount
        '
        Me.dtgAccount.AutoSizeRows = True
        Me.dtgAccount.Location = New System.Drawing.Point(363, 134)
        '
        'dtgAccount
        '
        Me.dtgAccount.MasterTemplate.AllowAddNewRow = False
        Me.dtgAccount.MasterTemplate.AllowDeleteRow = False
        Me.dtgAccount.MasterTemplate.AllowDragToGroup = False
        Me.dtgAccount.MasterTemplate.AllowEditRow = False
        Me.dtgAccount.MasterTemplate.AutoGenerateColumns = False
        Me.dtgAccount.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn6.FieldName = "acc_id"
        GridViewTextBoxColumn6.HeaderText = "acc_id"
        GridViewTextBoxColumn6.IsVisible = False
        GridViewTextBoxColumn6.Name = "acc_id"
        GridViewTextBoxColumn7.FieldName = "acc_name"
        GridViewTextBoxColumn7.HeaderText = "Usuario"
        GridViewTextBoxColumn7.Name = "acc_name"
        GridViewTextBoxColumn7.Width = 117
        GridViewTextBoxColumn8.FieldName = "acc_domain"
        GridViewTextBoxColumn8.HeaderText = "Dominio"
        GridViewTextBoxColumn8.Name = "acc_domain"
        GridViewTextBoxColumn8.Width = 114
        GridViewTextBoxColumn9.FieldName = "acc_pass"
        GridViewTextBoxColumn9.HeaderText = "pass"
        GridViewTextBoxColumn9.IsVisible = False
        GridViewTextBoxColumn9.Name = "acc_pass"
        GridViewTextBoxColumn9.Width = 41
        Me.dtgAccount.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn6, GridViewTextBoxColumn7, GridViewTextBoxColumn8, GridViewTextBoxColumn9})
        Me.dtgAccount.MasterTemplate.EnableGrouping = False
        Me.dtgAccount.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgAccount.Name = "dtgAccount"
        Me.dtgAccount.Size = New System.Drawing.Size(231, 85)
        Me.dtgAccount.TabIndex = 2
        Me.dtgAccount.Text = "RadGridView3"
        '
        'dtgServer
        '
        Me.dtgServer.AutoSizeRows = True
        Me.dtgServer.Location = New System.Drawing.Point(4, 43)
        '
        'dtgServer
        '
        Me.dtgServer.MasterTemplate.AllowAddNewRow = False
        Me.dtgServer.MasterTemplate.AllowDeleteRow = False
        Me.dtgServer.MasterTemplate.AllowDragToGroup = False
        Me.dtgServer.MasterTemplate.AllowEditRow = False
        Me.dtgServer.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn10.FieldName = "srv_id"
        GridViewTextBoxColumn10.HeaderText = "srv_id"
        GridViewTextBoxColumn10.IsVisible = False
        GridViewTextBoxColumn10.Name = "srv_id"
        GridViewTextBoxColumn11.FieldName = "srv_name"
        GridViewTextBoxColumn11.HeaderText = "Nombre"
        GridViewTextBoxColumn11.Name = "srv_name"
        GridViewTextBoxColumn11.Width = 118
        GridViewTextBoxColumn12.FieldName = "srv_hostname"
        GridViewTextBoxColumn12.HeaderText = "Hostname"
        GridViewTextBoxColumn12.Name = "srv_hostname"
        GridViewTextBoxColumn12.Width = 69
        GridViewTextBoxColumn13.FieldName = "srv_desc"
        GridViewTextBoxColumn13.HeaderText = "Descripcion"
        GridViewTextBoxColumn13.Name = "srv_desc"
        GridViewTextBoxColumn13.Width = 148
        GridViewCommandColumn1.AllowReorder = False
        GridViewCommandColumn1.AllowResize = False
        GridViewCommandColumn1.AllowSort = False
        GridViewCommandColumn1.FieldName = "addServer"
        GridViewCommandColumn1.HeaderText = ""
        GridViewCommandColumn1.Image = Global.Erp.My.Resources.Resources.add_button16x16
        GridViewCommandColumn1.MaxWidth = 20
        GridViewCommandColumn1.MinWidth = 20
        GridViewCommandColumn1.Name = "addServer"
        GridViewCommandColumn1.Width = 20
        Me.dtgServer.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn10, GridViewTextBoxColumn11, GridViewTextBoxColumn12, GridViewTextBoxColumn13, GridViewCommandColumn1})
        Me.dtgServer.MasterTemplate.EnableGrouping = False
        Me.dtgServer.MasterTemplate.ShowRowHeaderColumn = False
        Me.dtgServer.Name = "dtgServer"
        Me.dtgServer.Size = New System.Drawing.Size(353, 176)
        Me.dtgServer.TabIndex = 3
        Me.dtgServer.Text = "RadGridView1"
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.lblMensaje})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 226)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(606, 24)
        Me.RadStatusStrip1.TabIndex = 4
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        '
        'lblMensaje
        '
        Me.lblMensaje.AccessibleDescription = "Mensaje"
        Me.lblMensaje.AccessibleName = "Mensaje"
        Me.lblMensaje.Name = "lblMensaje"
        Me.RadStatusStrip1.SetSpring(Me.lblMensaje, False)
        Me.lblMensaje.Text = "Mensaje"
        Me.lblMensaje.TextWrap = True
        Me.lblMensaje.Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'RadTextBox1
        '
        Me.RadTextBox1.Location = New System.Drawing.Point(363, 12)
        Me.RadTextBox1.Name = "RadTextBox1"
        Me.RadTextBox1.NullText = "Busca IP..."
        Me.RadTextBox1.Size = New System.Drawing.Size(167, 20)
        Me.RadTextBox1.TabIndex = 5
        '
        'FrmAddServerProv
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(606, 250)
        Me.Controls.Add(Me.RadTextBox1)
        Me.Controls.Add(Me.dtgAccount)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.dtgNetwork)
        Me.Controls.Add(Me.dtgServer)
        Me.Controls.Add(Me.txtBuscaServer)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAddServerProv"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Agregar Servidor"
        CType(Me.txtBuscaServer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgNetwork.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgNetwork, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgAccount.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgAccount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgServer.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgServer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtBuscaServer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents dtgNetwork As Telerik.WinControls.UI.RadGridView
    Friend WithEvents dtgAccount As Telerik.WinControls.UI.RadGridView
    Friend WithEvents dtgServer As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents lblMensaje As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents RadTextBox1 As Telerik.WinControls.UI.RadTextBox
End Class

