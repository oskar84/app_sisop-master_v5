<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTerminalServer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTerminalServer))
        Me.RadSplitContainer1 = New Telerik.WinControls.UI.RadSplitContainer()
        Me.SplitPanel1 = New Telerik.WinControls.UI.SplitPanel()
        Me.tvRemotes = New Telerik.WinControls.UI.RadTreeView()
        Me.SplitPanel2 = New Telerik.WinControls.UI.SplitPanel()
        Me.srvMenu = New Telerik.WinControls.UI.RadContextMenu(Me.components)
        Me.srvDesconectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvConectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvAjusPantalla = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvFullScreen = New Telerik.WinControls.UI.RadMenuItem()
        Me.srvUndock = New Telerik.WinControls.UI.RadMenuItem()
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
        Me.lblTime = New Telerik.WinControls.UI.CommandBarLabel()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.TelerikMetroBlueTheme1 = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblVersion = New Telerik.WinControls.UI.RadLabelElement()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.srvConsole = New Telerik.WinControls.UI.RadContextMenu(Me.components)
        Me.consConectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.consDesconectar = New Telerik.WinControls.UI.RadMenuItem()
        Me.consUndock = New Telerik.WinControls.UI.RadMenuItem()
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadSplitContainer1.SuspendLayout()
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitPanel1.SuspendLayout()
        CType(Me.tvRemotes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadSplitContainer1
        '
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel1)
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel2)
        Me.RadSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadSplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.RadSplitContainer1.Name = "RadSplitContainer1"
        '
        '
        '
        Me.RadSplitContainer1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.RadSplitContainer1.Size = New System.Drawing.Size(665, 330)
        Me.RadSplitContainer1.SplitterWidth = 4
        Me.RadSplitContainer1.TabIndex = 5
        Me.RadSplitContainer1.TabStop = False
        Me.RadSplitContainer1.Text = "RadSplitContainer1"
        '
        'SplitPanel1
        '
        Me.SplitPanel1.Controls.Add(Me.tvRemotes)
        Me.SplitPanel1.Location = New System.Drawing.Point(0, 0)
        Me.SplitPanel1.Name = "SplitPanel1"
        '
        '
        '
        Me.SplitPanel1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel1.Size = New System.Drawing.Size(90, 330)
        Me.SplitPanel1.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(-0.3639144!, 0!)
        Me.SplitPanel1.SizeInfo.SplitterCorrection = New System.Drawing.Size(-216, 0)
        Me.SplitPanel1.TabIndex = 0
        Me.SplitPanel1.TabStop = False
        Me.SplitPanel1.Text = "SplitPanel1"
        '
        'tvRemotes
        '
        Me.tvRemotes.BackColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.tvRemotes.Cursor = System.Windows.Forms.Cursors.Default
        Me.tvRemotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tvRemotes.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.tvRemotes.ForeColor = System.Drawing.Color.Black
        Me.tvRemotes.Location = New System.Drawing.Point(0, 0)
        Me.tvRemotes.Name = "tvRemotes"
        Me.tvRemotes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.tvRemotes.Size = New System.Drawing.Size(90, 330)
        Me.tvRemotes.SpacingBetweenNodes = -1
        Me.tvRemotes.TabIndex = 0
        Me.tvRemotes.Text = "RadTreeView1"
        '
        'SplitPanel2
        '
        Me.SplitPanel2.BackColor = System.Drawing.Color.White
        Me.SplitPanel2.Location = New System.Drawing.Point(94, 0)
        Me.SplitPanel2.Name = "SplitPanel2"
        '
        '
        '
        Me.SplitPanel2.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel2.Size = New System.Drawing.Size(571, 330)
        Me.SplitPanel2.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(0.3639144!, 0!)
        Me.SplitPanel2.SizeInfo.SplitterCorrection = New System.Drawing.Size(186, 0)
        Me.SplitPanel2.TabIndex = 1
        Me.SplitPanel2.TabStop = False
        Me.SplitPanel2.Text = "Prueba"
        '
        'srvMenu
        '
        Me.srvMenu.Items.AddRange(New Telerik.WinControls.RadItem() {Me.srvDesconectar, Me.srvConectar, Me.srvAjusPantalla, Me.srvFullScreen, Me.srvUndock})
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
        'srvConectar
        '
        Me.srvConectar.AccessibleDescription = "Conectar"
        Me.srvConectar.AccessibleName = "Conectar"
        Me.srvConectar.Image = Global.Erp.My.Resources.Resources.computer_network_ok216x16
        Me.srvConectar.Name = "srvConectar"
        Me.srvConectar.Text = "Conectar"
        Me.srvConectar.Visibility = Telerik.WinControls.ElementVisibility.Visible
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
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(665, 30)
        Me.RadCommandBar1.TabIndex = 6
        Me.RadCommandBar1.Text = "Undock"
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnUpdate, Me.CommandBarSeparator1, Me.btnResize, Me.CommandBarSeparator2, Me.btnFullScreen, Me.CommandBarSeparator3, Me.btnUndock, Me.lblTime})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'btnUpdate
        '
        Me.btnUpdate.AccessibleDescription = "Actualizar Datos"
        Me.btnUpdate.AccessibleName = "btnUpdate"
        Me.btnUpdate.DisplayName = "CommandBarButton1"
        Me.btnUpdate.Image = Global.Erp.My.Resources.Resources.screen_update16x16
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Text = "Actualizar Datos"
        Me.btnUpdate.Visibility = Telerik.WinControls.ElementVisibility.Visible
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
        'lblTime
        '
        Me.lblTime.AccessibleDescription = "Tiempo Restante"
        Me.lblTime.AccessibleName = "Tiempo Restante"
        Me.lblTime.Alignment = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTime.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblTime.BackColor2 = System.Drawing.SystemColors.Control
        Me.lblTime.BorderTopColor = System.Drawing.SystemColors.ControlDark
        Me.lblTime.DisplayName = "Tiempo Restante"
        Me.lblTime.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblTime.HorizontalLineColor = System.Drawing.SystemColors.Control
        Me.lblTime.Name = "lblTime"
        Me.lblTime.StretchHorizontally = True
        Me.lblTime.Text = "Tiempo Restante"
        Me.lblTime.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTime.TextOrientation = System.Windows.Forms.Orientation.Horizontal
        Me.lblTime.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'RadPanel1
        '
        Me.RadPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadPanel1.Controls.Add(Me.RadSplitContainer1)
        Me.RadPanel1.Location = New System.Drawing.Point(0, 30)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(665, 330)
        Me.RadPanel1.TabIndex = 7
        Me.RadPanel1.Text = "RadPanel1"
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
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 60000
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "CommandBarStripElement2"
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        '
        'srvConsole
        '
        Me.srvConsole.Items.AddRange(New Telerik.WinControls.RadItem() {Me.consConectar, Me.consDesconectar, Me.consUndock})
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
        'FrmTerminalServer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(665, 387)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadPanel1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "FrmTerminalServer"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.Text = "Terminal Services"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadSplitContainer1.ResumeLayout(False)
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitPanel1.ResumeLayout(False)
        CType(Me.tvRemotes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadSplitContainer1 As Telerik.WinControls.UI.RadSplitContainer
    Friend WithEvents SplitPanel1 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents SplitPanel2 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents tvRemotes As Telerik.WinControls.UI.RadTreeView
    Friend WithEvents srvMenu As Telerik.WinControls.UI.RadContextMenu
    Friend WithEvents srvConectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvDesconectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvAjusPantalla As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents TelerikMetroBlueTheme1 As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents btnUpdate As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnUndock As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnResize As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents lblVersion As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents btnFullScreen As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents srvFullScreen As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents srvUndock As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents srvConsole As Telerik.WinControls.UI.RadContextMenu
    Friend WithEvents consConectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents consDesconectar As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents consUndock As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents lblTime As Telerik.WinControls.UI.CommandBarLabel


    'Friend WithEvents srvReconectar As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem1 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem2 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuItem3 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenuSeparatorItem1 As Telerik.WinControls.UI.RadMenuSeparatorItem
    'Friend WithEvents RadMenuItem4 As Telerik.WinControls.UI.RadMenuItem
    'Friend WithEvents RadMenu1 As Telerik.WinControls.UI.RadDropDownMenu
End Class

