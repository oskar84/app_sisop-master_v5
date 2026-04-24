<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTerminalServerADM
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
        Dim AutoHideGroup1 As Telerik.WinControls.UI.Docking.AutoHideGroup = New Telerik.WinControls.UI.Docking.AutoHideGroup()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTerminalServerADM))
        Me.DockWindowPlaceholder1 = New Telerik.WinControls.UI.Docking.DockWindowPlaceholder()
        Me.RadSplitContainer1 = New Telerik.WinControls.UI.RadSplitContainer()
        Me.SplitPanel2 = New Telerik.WinControls.UI.SplitPanel()
        Me.tvRemotes = New Telerik.WinControls.UI.RadTreeView()
        Me.srvMenu = New Telerik.WinControls.UI.RadContextMenu(Me.components)
        Me.srvConectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvDesconectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvAjusPantalla = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvFullScreen = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvUndock = New Telerik.WinControls.UI.RadMenuItem()
        Me.btnRemove = New Telerik.WinControls.UI.RadMenuItem()
        Me.TelerikMetroBlueTheme1 = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblVersion = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.srvConsole = New Telerik.WinControls.UI.RadContextMenu(Me.components)
        Me.consConectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.consDesconectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.consUndock = New Telerik.WinControls.UI.RadMenuItem()
        Me.consRemove = New Telerik.WinControls.UI.RadMenuItem()
        Me.RadDock1 = New Telerik.WinControls.UI.Docking.RadDock()
        Me.ToolWindow1 = New Telerik.WinControls.UI.Docking.ToolWindow()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnUpdate = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnResize = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnFullScreen = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnUndock = New Telerik.WinControls.UI.CommandBarButton()
        Me.ToolTabStrip1 = New Telerik.WinControls.UI.Docking.ToolTabStrip()
        Me.DocumentContainer1 = New Telerik.WinControls.UI.Docking.DocumentContainer()
        Me.DocumentTabStrip1 = New Telerik.WinControls.UI.Docking.DocumentTabStrip()
        Me.DocumentWindow1 = New Telerik.WinControls.UI.Docking.DocumentWindow()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.btnGroupAdd = New Telerik.WinControls.UI.CommandBarButton()
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadSplitContainer1.SuspendLayout()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tvRemotes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDock1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadDock1.SuspendLayout()
        Me.ToolWindow1.SuspendLayout()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolTabStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolTabStrip1.SuspendLayout()
        CType(Me.DocumentContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DocumentContainer1.SuspendLayout()
        CType(Me.DocumentTabStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DocumentTabStrip1.SuspendLayout()
        Me.DocumentWindow1.SuspendLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DockWindowPlaceholder1
        '
        Me.DockWindowPlaceholder1.DockWindowName = "ToolWindow1"
        Me.DockWindowPlaceholder1.DockWindowText = "Servidores"
        Me.DockWindowPlaceholder1.Location = New System.Drawing.Point(0, 0)
        Me.DockWindowPlaceholder1.Name = "DockWindowPlaceholder1"
        Me.DockWindowPlaceholder1.PreviousDockState = Telerik.WinControls.UI.Docking.DockState.Docked
        Me.DockWindowPlaceholder1.Size = New System.Drawing.Size(200, 200)
        Me.DockWindowPlaceholder1.Text = "DockWindowPlaceholder1"
        '
        'RadSplitContainer1
        '
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel2)
        Me.RadSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadSplitContainer1.IsCleanUpTarget = True
        Me.RadSplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.RadSplitContainer1.Name = "RadSplitContainer1"
        Me.RadSplitContainer1.Padding = New System.Windows.Forms.Padding(5)
        '
        '
        '
        Me.RadSplitContainer1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.RadSplitContainer1.Size = New System.Drawing.Size(465, 341)
        Me.RadSplitContainer1.SplitterWidth = 4
        Me.RadSplitContainer1.TabIndex = 5
        Me.RadSplitContainer1.TabStop = False
        Me.RadSplitContainer1.Text = "RadSplitContainer1"
        '
        'SplitPanel2
        '
        Me.SplitPanel2.BackColor = System.Drawing.Color.White
        Me.SplitPanel2.Location = New System.Drawing.Point(0, 0)
        Me.SplitPanel2.Name = "SplitPanel2"
        '
        '
        '
        Me.SplitPanel2.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel2.Size = New System.Drawing.Size(465, 341)
        Me.SplitPanel2.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(0.3668684!, 0.0!)
        Me.SplitPanel2.SizeInfo.SplitterCorrection = New System.Drawing.Size(188, 0)
        Me.SplitPanel2.TabIndex = 1
        Me.SplitPanel2.TabStop = False
        Me.SplitPanel2.Text = "Prueba"
        '
        'tvRemotes
        '
        Me.tvRemotes.AllowDragDrop = True
        Me.tvRemotes.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tvRemotes.Cursor = System.Windows.Forms.Cursors.Default
        Me.tvRemotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tvRemotes.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.tvRemotes.ForeColor = System.Drawing.Color.Black
        Me.tvRemotes.Location = New System.Drawing.Point(0, 34)
        Me.tvRemotes.Name = "tvRemotes"
        Me.tvRemotes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.tvRemotes.Size = New System.Drawing.Size(172, 293)
        Me.tvRemotes.SpacingBetweenNodes = -1
        Me.tvRemotes.TabIndex = 0
        Me.tvRemotes.Text = "RadTreeView1"
        '
        'srvMenu
        '
        Me.srvMenu.Items.AddRange(New Telerik.WinControls.RadItem() {Me.srvConectar, Me.srvDesconectar, Me.srvAjusPantalla, Me.srvFullScreen, Me.srvUndock, Me.btnRemove})
        '
        'srvConectar
        '
        Me.srvConectar.AccessibleDescription = "Conectar"
        Me.srvConectar.AccessibleName = "Conectar"
        Me.srvConectar.Image = Global.Erp.My.Resources.Resources.computer_network_ok216x16
        Me.srvConectar.Name = "srvConectar"
        Me.srvConectar.Text = "Conectar"
        Me.srvConectar.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'srvDesconectar
        '
        Me.srvDesconectar.AccessibleDescription = "Desconectar"
        Me.srvDesconectar.AccessibleName = "Desconectar"
        Me.srvDesconectar.Image = Global.Erp.My.Resources.Resources.computer_network_delete216x16
        Me.srvDesconectar.Name = "srvDesconectar"
        Me.srvDesconectar.Text = "Desconectar"
        Me.srvDesconectar.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'srvAjusPantalla
        '
        Me.srvAjusPantalla.AccessibleDescription = "Ajustar Pantalla"
        Me.srvAjusPantalla.AccessibleName = "Ajustar Pantalla"
        Me.srvAjusPantalla.Image = Global.Erp.My.Resources.Resources.full_screen16x16
        Me.srvAjusPantalla.Name = "srvAjusPantalla"
        Me.srvAjusPantalla.Text = "Ajustar Pantalla"
        Me.srvAjusPantalla.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'srvFullScreen
        '
        Me.srvFullScreen.AccessibleDescription = "Pantalla Completa"
        Me.srvFullScreen.AccessibleName = "Pantalla Completa"
        Me.srvFullScreen.Image = Global.Erp.My.Resources.Resources.full_screen_216x16
        Me.srvFullScreen.Name = "srvFullScreen"
        Me.srvFullScreen.Text = "Pantalla Completa"
        Me.srvFullScreen.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'srvUndock
        '
        Me.srvUndock.AccessibleDescription = "RadMenuItem1"
        Me.srvUndock.AccessibleName = "RadMenuItem1"
        Me.srvUndock.Image = Global.Erp.My.Resources.Resources.screens16x16
        Me.srvUndock.Name = "srvUndock"
        Me.srvUndock.Text = "Undock"
        Me.srvUndock.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'btnRemove
        '
        Me.btnRemove.AccessibleDescription = "Quitar"
        Me.btnRemove.AccessibleName = "Quitar"
        Me.btnRemove.Image = Global.Erp.My.Resources.Resources.computer_network_remove16x16
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Text = "Quitar"
        Me.btnRemove.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.lblVersion})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 363)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(665, 24)
        Me.RadStatusStrip1.TabIndex = 8
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        '
        'lblVersion
        '
        Me.lblVersion.AccessibleDescription = "RadLabelElement1"
        Me.lblVersion.AccessibleName = "RadLabelElement1"
        Me.lblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblVersion.Name = "lblVersion"
        Me.RadStatusStrip1.SetSpring(Me.lblVersion, False)
        Me.lblVersion.Text = "RadLabelElement1"
        Me.lblVersion.TextWrap = True
        Me.lblVersion.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "CommandBarStripElement2"
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        '
        'srvConsole
        '
        Me.srvConsole.Items.AddRange(New Telerik.WinControls.RadItem() {Me.consConectar, Me.consDesconectar, Me.consUndock, Me.consRemove})
        '
        'consConectar
        '
        Me.consConectar.AccessibleDescription = "Conectar"
        Me.consConectar.AccessibleName = "Conectar"
        Me.consConectar.Image = Global.Erp.My.Resources.Resources.console_accept16x16
        Me.consConectar.Name = "consConectar"
        Me.consConectar.Text = "Conectar"
        Me.consConectar.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'consDesconectar
        '
        Me.consDesconectar.AccessibleDescription = "Desconectar"
        Me.consDesconectar.AccessibleName = "Desconectar"
        Me.consDesconectar.Image = Global.Erp.My.Resources.Resources.console_delete16x16
        Me.consDesconectar.Name = "consDesconectar"
        Me.consDesconectar.Text = "Desconectar"
        Me.consDesconectar.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'consUndock
        '
        Me.consUndock.AccessibleDescription = "Undock"
        Me.consUndock.AccessibleName = "Undock"
        Me.consUndock.Name = "consUndock"
        Me.consUndock.Text = "Undock"
        Me.consUndock.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'consRemove
        '
        Me.consRemove.AccessibleDescription = "Quitar"
        Me.consRemove.AccessibleName = "Quitar"
        Me.consRemove.Image = Global.Erp.My.Resources.Resources.console_delete16x16
        Me.consRemove.Name = "consRemove"
        Me.consRemove.Text = "Quitar"
        Me.consRemove.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'RadDock1
        '
        Me.RadDock1.ActiveWindow = Me.ToolWindow1
        Me.RadDock1.CausesValidation = False
        Me.RadDock1.Controls.Add(Me.ToolTabStrip1)
        Me.RadDock1.Controls.Add(Me.DocumentContainer1)
        Me.RadDock1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadDock1.IsCleanUpTarget = True
        Me.RadDock1.Location = New System.Drawing.Point(0, 0)
        Me.RadDock1.MainDocumentContainer = Me.DocumentContainer1
        Me.RadDock1.Name = "RadDock1"
        '
        '
        '
        Me.RadDock1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        AutoHideGroup1.Windows.Add(Me.DockWindowPlaceholder1)
        Me.RadDock1.SerializableAutoHideContainer.LeftAutoHideGroups.Add(AutoHideGroup1)
        Me.RadDock1.Size = New System.Drawing.Size(665, 363)
        Me.RadDock1.TabIndex = 9
        Me.RadDock1.TabStop = False
        Me.RadDock1.Text = "RadDock1"
        '
        'ToolWindow1
        '
        Me.ToolWindow1.Caption = Nothing
        Me.ToolWindow1.Controls.Add(Me.tvRemotes)
        Me.ToolWindow1.Controls.Add(Me.RadCommandBar1)
        Me.ToolWindow1.Location = New System.Drawing.Point(1, 24)
        Me.ToolWindow1.Name = "ToolWindow1"
        Me.ToolWindow1.PreviousDockState = Telerik.WinControls.UI.Docking.DockState.Docked
        Me.ToolWindow1.Size = New System.Drawing.Size(172, 327)
        Me.ToolWindow1.Text = "Servidores"
        Me.ToolWindow1.ToolCaptionButtons = Telerik.WinControls.UI.Docking.ToolStripCaptionButtons.AutoHide
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(172, 34)
        Me.RadCommandBar1.TabIndex = 7
        Me.RadCommandBar1.Text = "Undock"
        Me.RadCommandBar1.ThemeName = "TelerikMetroBlue"
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        Me.CommandBarRowElement1.Text = ""
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnUpdate, Me.CommandBarSeparator1, Me.btnResize, Me.CommandBarSeparator2, Me.btnFullScreen, Me.CommandBarSeparator3, Me.btnUndock, Me.CommandBarSeparator4, Me.btnGroupAdd})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.StretchVertically = True
        '
        'btnUpdate
        '
        Me.btnUpdate.AccessibleDescription = "Actualizar Datos"
        Me.btnUpdate.AccessibleName = "btnUpdate"
        Me.btnUpdate.DisplayName = "CommandBarButton1"
        Me.btnUpdate.Image = Global.Erp.My.Resources.Resources.screen_update16x16
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Text = "Actualizar Datos"
        Me.btnUpdate.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.AccessibleDescription = "CommandBarSeparator1"
        Me.CommandBarSeparator1.AccessibleName = "CommandBarSeparator1"
        Me.CommandBarSeparator1.DisplayName = "CommandBarSeparator1"
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.CommandBarSeparator1.Visibility = Telerik.WinControls.ElementVisibility.Visible
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
        '
        'btnResize
        '
        Me.btnResize.AccessibleDescription = "Ajustar Tamaño"
        Me.btnResize.AccessibleName = "btnResize"
        Me.btnResize.DisplayName = "CommandBarButton3"
        Me.btnResize.Image = Global.Erp.My.Resources.Resources.full_screen16x16
        Me.btnResize.Name = "btnResize"
        Me.btnResize.Text = "Ajustar Tamaño"
        Me.btnResize.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.AccessibleDescription = "CommandBarSeparator2"
        Me.CommandBarSeparator2.AccessibleName = "CommandBarSeparator2"
        Me.CommandBarSeparator2.DisplayName = "CommandBarSeparator2"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.Visibility = Telerik.WinControls.ElementVisibility.Visible
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'btnFullScreen
        '
        Me.btnFullScreen.AccessibleDescription = "Pantalla Completa"
        Me.btnFullScreen.AccessibleName = "btnFullScreen"
        Me.btnFullScreen.DisplayName = "CommandBarButton1"
        Me.btnFullScreen.Image = Global.Erp.My.Resources.Resources.full_screen_216x16
        Me.btnFullScreen.Name = "btnFullScreen"
        Me.btnFullScreen.Text = "Pantalla Completa"
        Me.btnFullScreen.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.AccessibleDescription = "CommandBarSeparator3"
        Me.CommandBarSeparator3.AccessibleName = "CommandBarSeparator3"
        Me.CommandBarSeparator3.DisplayName = "CommandBarSeparator3"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
        '
        'btnUndock
        '
        Me.btnUndock.AccessibleDescription = "Undock"
        Me.btnUndock.AccessibleName = "btnUndock"
        Me.btnUndock.DisplayName = "CommandBarButton2"
        Me.btnUndock.Image = Global.Erp.My.Resources.Resources.screens16x16
        Me.btnUndock.Name = "btnUndock"
        Me.btnUndock.Text = "Undock"
        Me.btnUndock.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'ToolTabStrip1
        '
        Me.ToolTabStrip1.CanUpdateChildIndex = True
        Me.ToolTabStrip1.Controls.Add(Me.ToolWindow1)
        Me.ToolTabStrip1.Location = New System.Drawing.Point(5, 5)
        Me.ToolTabStrip1.Name = "ToolTabStrip1"
        '
        '
        '
        Me.ToolTabStrip1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.ToolTabStrip1.SelectedIndex = 0
        Me.ToolTabStrip1.Size = New System.Drawing.Size(174, 353)
        Me.ToolTabStrip1.SizeInfo.AbsoluteSize = New System.Drawing.Size(174, 200)
        Me.ToolTabStrip1.SizeInfo.SplitterCorrection = New System.Drawing.Size(-26, 0)
        Me.ToolTabStrip1.TabIndex = 1
        Me.ToolTabStrip1.TabStop = False
        Me.ToolTabStrip1.TabStripVisible = False
        '
        'DocumentContainer1
        '
        Me.DocumentContainer1.CausesValidation = False
        Me.DocumentContainer1.Controls.Add(Me.DocumentTabStrip1)
        Me.DocumentContainer1.Name = "DocumentContainer1"
        '
        '
        '
        Me.DocumentContainer1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.DocumentContainer1.SizeInfo.AbsoluteSize = New System.Drawing.Size(477, 200)
        Me.DocumentContainer1.SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Fill
        Me.DocumentContainer1.SizeInfo.SplitterCorrection = New System.Drawing.Size(26, 0)
        Me.DocumentContainer1.TabIndex = 2
        '
        'DocumentTabStrip1
        '
        Me.DocumentTabStrip1.CanUpdateChildIndex = True
        Me.DocumentTabStrip1.CausesValidation = False
        Me.DocumentTabStrip1.Controls.Add(Me.DocumentWindow1)
        Me.DocumentTabStrip1.Location = New System.Drawing.Point(0, 0)
        Me.DocumentTabStrip1.Name = "DocumentTabStrip1"
        '
        '
        '
        Me.DocumentTabStrip1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.DocumentTabStrip1.SelectedIndex = 0
        Me.DocumentTabStrip1.Size = New System.Drawing.Size(477, 353)
        Me.DocumentTabStrip1.TabIndex = 0
        Me.DocumentTabStrip1.TabStop = False
        Me.DocumentTabStrip1.TabStripVisible = False
        '
        'DocumentWindow1
        '
        Me.DocumentWindow1.Controls.Add(Me.RadSplitContainer1)
        Me.DocumentWindow1.Location = New System.Drawing.Point(6, 6)
        Me.DocumentWindow1.Name = "DocumentWindow1"
        Me.DocumentWindow1.PreviousDockState = Telerik.WinControls.UI.Docking.DockState.TabbedDocument
        Me.DocumentWindow1.Size = New System.Drawing.Size(465, 341)
        Me.DocumentWindow1.Text = "documentWindow1"
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.AccessibleDescription = "CommandBarSeparator4"
        Me.CommandBarSeparator4.AccessibleName = "CommandBarSeparator4"
        Me.CommandBarSeparator4.DisplayName = "CommandBarSeparator4"
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.CommandBarSeparator4.Text = ""
        Me.CommandBarSeparator4.Visibility = Telerik.WinControls.ElementVisibility.Visible
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'btnGroupAdd
        '
        Me.btnGroupAdd.AccessibleDescription = "Nuevo Grupo"
        Me.btnGroupAdd.AccessibleName = "Nuevo Grupo"
        Me.btnGroupAdd.DisplayName = "CommandBarButton1"
        Me.btnGroupAdd.Image = Global.Erp.My.Resources.Resources.computers_network16x16
        Me.btnGroupAdd.Name = "btnGroupAdd"
        Me.btnGroupAdd.Text = "Nuevo Grupo"
        Me.btnGroupAdd.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'FrmTerminalServerADM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(665, 387)
        Me.Controls.Add(Me.RadDock1)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "FrmTerminalServerADM"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.Text = "Terminal Services"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadSplitContainer1.ResumeLayout(False)
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tvRemotes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDock1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadDock1.ResumeLayout(False)
        Me.ToolWindow1.ResumeLayout(False)
        Me.ToolWindow1.PerformLayout()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolTabStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolTabStrip1.ResumeLayout(False)
        CType(Me.DocumentContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DocumentContainer1.ResumeLayout(False)
        CType(Me.DocumentTabStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DocumentTabStrip1.ResumeLayout(False)
        Me.DocumentWindow1.ResumeLayout(False)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadSplitContainer1 As Telerik.WinControls.UI.RadSplitContainer
    Friend WithEvents tvRemotes As Telerik.WinControls.UI.RadTreeView
    Friend WithEvents srvMenu As Telerik.WinControls.UI.RadContextMenu
    Friend WithEvents srvConectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvDesconectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvAjusPantalla As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents TelerikMetroBlueTheme1 As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents lblVersion As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents srvFullScreen As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvUndock As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnRemove As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvConsole As Telerik.WinControls.UI.RadContextMenu
    Friend WithEvents consConectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents consDesconectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents consUndock As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents consRemove As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents SplitPanel2 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents RadDock1 As Telerik.WinControls.UI.Docking.RadDock
    Friend WithEvents ToolWindow1 As Telerik.WinControls.UI.Docking.ToolWindow
    Friend WithEvents ToolTabStrip1 As Telerik.WinControls.UI.Docking.ToolTabStrip
    Friend WithEvents DocumentContainer1 As Telerik.WinControls.UI.Docking.DocumentContainer
    Friend WithEvents DocumentTabStrip1 As Telerik.WinControls.UI.Docking.DocumentTabStrip
    Friend WithEvents DocumentWindow1 As Telerik.WinControls.UI.Docking.DocumentWindow
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnUpdate As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnResize As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnFullScreen As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnUndock As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents DockWindowPlaceholder1 As Telerik.WinControls.UI.Docking.DockWindowPlaceholder
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnGroupAdd As Telerik.WinControls.UI.CommandBarButton

    'Friend WithEvents srvReconectar As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem1 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem2 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem3 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuSeparatorItem1 As Telerik.WinControls.UI.RadMenuSeparatorItem
    'Friend WithEvents RadMenuItem4 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenu1 As Telerik.WinControls.UI.RadDropDownMenu
End Class

