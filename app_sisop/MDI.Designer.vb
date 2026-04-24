<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MDI
    Inherits Telerik.WinControls.UI.RadRibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MDI))
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblVersion = New Telerik.WinControls.UI.RadLabelElement()
        Me.pgbIdle = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.TelerikMetroBlueTheme1 = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadRibbonBarGroup3 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.RadRibbonBar = New Telerik.WinControls.UI.RadRibbonBar()
        Me.RadRibbonBarBackstageView1 = New Telerik.WinControls.UI.RadRibbonBarBackstageView()
        Me.tbPassword = New Telerik.WinControls.UI.RibbonTab()
        Me.rbgPassword = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnPassword = New Telerik.WinControls.UI.RadButtonElement()
        Me.btnNuevoServer = New Telerik.WinControls.UI.RadButtonElement()
        Me.RadRibbonBarGroup2 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnProveedor = New Telerik.WinControls.UI.RadButtonElement()
        Me.btnAgregaAcceso = New Telerik.WinControls.UI.RadButtonElement()
        Me.RadRibbonBarGroup6 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnRDP = New Telerik.WinControls.UI.RadButtonElement()
        Me.RadRibbonBarGroup9 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnSyncDB = New Telerik.WinControls.UI.RadButtonElement()
        Me.tbUser = New Telerik.WinControls.UI.RibbonTab()
        Me.RadRibbonBarGroup1 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnUsuarios = New Telerik.WinControls.UI.RadButtonElement()
        Me.btnGrupos = New Telerik.WinControls.UI.RadButtonElement()
        Me.RadRibbonBarGroup4 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnWorkGroup = New Telerik.WinControls.UI.RadButtonElement()
        Me.RadButtonElement2 = New Telerik.WinControls.UI.RadButtonElement()
        Me.RibbonTab1 = New Telerik.WinControls.UI.RibbonTab()
        Me.RadRibbonBarGroup5 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnSistema = New Telerik.WinControls.UI.RadButtonElement()
        Me.btnArquitectura = New Telerik.WinControls.UI.RadButtonElement()
        Me.RibbonTab2 = New Telerik.WinControls.UI.RibbonTab()
        Me.RadRibbonBarGroup7 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnCertificados = New Telerik.WinControls.UI.RadButtonElement()
        Me.RibbonTab3 = New Telerik.WinControls.UI.RibbonTab()
        Me.RadRibbonBarGroup8 = New Telerik.WinControls.UI.RadRibbonBarGroup()
        Me.btnCalendar = New Telerik.WinControls.UI.RadButtonElement()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnChangePassword = New Telerik.WinControls.UI.RadMenuButtonItem()
        Me.btnConfig = New Telerik.WinControls.UI.RadMenuButtonItem()
        Me.btnAbout = New Telerik.WinControls.UI.RadMenuButtonItem()
        Me.btnSalir = New Telerik.WinControls.UI.RadMenuButtonItem()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadRibbonBar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadRibbonBar.SuspendLayout()
        CType(Me.RadRibbonBarBackstageView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.lblVersion, Me.pgbIdle})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 499)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(867, 25)
        Me.RadStatusStrip1.SizingGrip = False
        Me.RadStatusStrip1.TabIndex = 1
        Me.RadStatusStrip1.ThemeName = "TelerikMetroBlue"
        '
        'lblVersion
        '
        Me.lblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblVersion.Name = "lblVersion"
        Me.RadStatusStrip1.SetSpring(Me.lblVersion, True)
        Me.lblVersion.Text = "Version"
        Me.lblVersion.TextWrap = True
        '
        'pgbIdle
        '
        Me.pgbIdle.AutoSize = False
        Me.pgbIdle.Bounds = New System.Drawing.Rectangle(0, 0, 200, 19)
        Me.pgbIdle.Name = "pgbIdle"
        Me.pgbIdle.SeparatorColor1 = System.Drawing.Color.White
        Me.pgbIdle.SeparatorColor2 = System.Drawing.Color.White
        Me.pgbIdle.SeparatorColor3 = System.Drawing.Color.White
        Me.pgbIdle.SeparatorColor4 = System.Drawing.Color.White
        Me.pgbIdle.SeparatorGradientAngle = 0
        Me.pgbIdle.SeparatorGradientPercentage1 = 0.4!
        Me.pgbIdle.SeparatorGradientPercentage2 = 0.6!
        Me.pgbIdle.SeparatorNumberOfColors = 2
        Me.RadStatusStrip1.SetSpring(Me.pgbIdle, False)
        Me.pgbIdle.StepWidth = 14
        Me.pgbIdle.SweepAngle = 90
        '
        'RadLabel3
        '
        Me.RadLabel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RadLabel3.AutoSize = False
        Me.RadLabel3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel3.Location = New System.Drawing.Point(709, 118)
        Me.RadLabel3.MaximumSize = New System.Drawing.Size(143, 30)
        Me.RadLabel3.MinimumSize = New System.Drawing.Size(143, 30)
        Me.RadLabel3.Name = "RadLabel3"
        '
        '
        '
        Me.RadLabel3.RootElement.MaxSize = New System.Drawing.Size(143, 30)
        Me.RadLabel3.RootElement.MinSize = New System.Drawing.Size(143, 30)
        Me.RadLabel3.Size = New System.Drawing.Size(143, 30)
        Me.RadLabel3.TabIndex = 15
        Me.RadLabel3.Text = "<html>Gestion de TI</html>"
        Me.RadLabel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RadRibbonBarGroup3
        '
        Me.RadRibbonBarGroup3.Margin = New System.Windows.Forms.Padding(0)
        Me.RadRibbonBarGroup3.MaxSize = New System.Drawing.Size(0, 0)
        Me.RadRibbonBarGroup3.MinSize = New System.Drawing.Size(0, 0)
        Me.RadRibbonBarGroup3.Name = "RadRibbonBarGroup3"
        '
        'RadRibbonBar
        '
        Me.RadRibbonBar.BackstageControl = Me.RadRibbonBarBackstageView1
        Me.RadRibbonBar.CommandTabs.AddRange(New Telerik.WinControls.RadItem() {Me.tbPassword, Me.tbUser, Me.RibbonTab1, Me.RibbonTab2, Me.RibbonTab3})
        Me.RadRibbonBar.Controls.Add(Me.PictureBox1)
        Me.RadRibbonBar.Location = New System.Drawing.Point(0, 0)
        Me.RadRibbonBar.Name = "RadRibbonBar"
        Me.RadRibbonBar.ShowExpandButton = False
        Me.RadRibbonBar.Size = New System.Drawing.Size(867, 158)
        Me.RadRibbonBar.StartButtonImage = CType(resources.GetObject("RadRibbonBar.StartButtonImage"), System.Drawing.Image)
        Me.RadRibbonBar.StartMenuItems.AddRange(New Telerik.WinControls.RadItem() {Me.btnChangePassword, Me.btnConfig, Me.btnAbout, Me.btnSalir})
        Me.RadRibbonBar.TabIndex = 3
        Me.RadRibbonBar.TabStop = False
        Me.RadRibbonBar.Text = "Gestion de TI"
        Me.RadRibbonBar.ThemeName = "TelerikMetroBlue"
        CType(Me.RadRibbonBar.GetChildAt(0), Telerik.WinControls.UI.RadRibbonBarElement).Text = "Gestion de TI"
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5), Telerik.WinControls.UI.RadApplicationMenuButtonElement).Image = CType(resources.GetObject("resource.Image"), System.Drawing.Image)
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor2 = System.Drawing.SystemColors.Control
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor3 = System.Drawing.Color.Transparent
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor4 = System.Drawing.Color.Transparent
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).GradientStyle = Telerik.WinControls.GradientStyles.Solid
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).GradientAngle = 90.0!
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).GradientPercentage = 0.5!
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).GradientPercentage2 = 0.666!
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(172, Byte), Integer))
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(1).GetChildAt(1), Telerik.WinControls.Primitives.TextPrimitive).Alignment = System.Drawing.ContentAlignment.MiddleCenter
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(5).GetChildAt(1).GetChildAt(1).GetChildAt(1).GetChildAt(1), Telerik.WinControls.Primitives.TextPrimitive).Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        CType(Me.RadRibbonBar.GetChildAt(0).GetChildAt(6).GetChildAt(1), Telerik.WinControls.UI.LightVisualElement).Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'RadRibbonBarBackstageView1
        '
        Me.RadRibbonBarBackstageView1.EnableKeyMap = True
        Me.RadRibbonBarBackstageView1.Location = New System.Drawing.Point(0, 58)
        Me.RadRibbonBarBackstageView1.Name = "RadRibbonBarBackstageView1"
        Me.RadRibbonBarBackstageView1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.RadRibbonBarBackstageView1.SelectedItem = Nothing
        Me.RadRibbonBarBackstageView1.Size = New System.Drawing.Size(867, 379)
        Me.RadRibbonBarBackstageView1.TabIndex = 17
        '
        'tbPassword
        '
        Me.tbPassword.AccessibleDescription = "Password"
        Me.tbPassword.AccessibleName = "Password"
        Me.tbPassword.AutoEllipsis = False
        Me.tbPassword.IsSelected = True
        Me.tbPassword.Items.AddRange(New Telerik.WinControls.RadItem() {Me.rbgPassword, Me.RadRibbonBarGroup2, Me.RadRibbonBarGroup6, Me.RadRibbonBarGroup9})
        Me.tbPassword.Name = "tbPassword"
        Me.tbPassword.Text = "Servidores"
        Me.tbPassword.UseMnemonic = False
        '
        'rbgPassword
        '
        Me.rbgPassword.AccessibleDescription = "Password"
        Me.rbgPassword.AccessibleName = "Password"
        Me.rbgPassword.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnPassword, Me.btnNuevoServer})
        Me.rbgPassword.Name = "rbgPassword"
        Me.rbgPassword.Text = "Accesos"
        '
        'btnPassword
        '
        Me.btnPassword.AccessibleDescription = "RadButtonElement1"
        Me.btnPassword.AccessibleName = "RadButtonElement1"
        Me.btnPassword.Image = Global.Erp.My.Resources.Resources.key_employee48x48
        Me.btnPassword.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnPassword.Name = "btnPassword"
        Me.btnPassword.Text = "Password"
        Me.btnPassword.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnNuevoServer
        '
        Me.btnNuevoServer.AccessibleDescription = "RadButtonElement2"
        Me.btnNuevoServer.AccessibleName = "RadButtonElement2"
        Me.btnNuevoServer.Image = Global.Erp.My.Resources.Resources.server_add48x48
        Me.btnNuevoServer.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnNuevoServer.Name = "btnNuevoServer"
        Me.btnNuevoServer.Text = "Servidor"
        Me.btnNuevoServer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadRibbonBarGroup2
        '
        Me.RadRibbonBarGroup2.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnProveedor, Me.btnAgregaAcceso})
        Me.RadRibbonBarGroup2.Name = "RadRibbonBarGroup2"
        Me.RadRibbonBarGroup2.Text = "Proveedores"
        '
        'btnProveedor
        '
        Me.btnProveedor.Image = Global.Erp.My.Resources.Resources.computer_user48x48
        Me.btnProveedor.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnProveedor.Name = "btnProveedor"
        Me.btnProveedor.Text = "Accesos"
        Me.btnProveedor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnAgregaAcceso
        '
        Me.btnAgregaAcceso.Image = Global.Erp.My.Resources.Resources.computer_add
        Me.btnAgregaAcceso.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnAgregaAcceso.Name = "btnAgregaAcceso"
        Me.btnAgregaAcceso.Text = "Nuevo Acceso"
        Me.btnAgregaAcceso.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadRibbonBarGroup6
        '
        Me.RadRibbonBarGroup6.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnRDP})
        Me.RadRibbonBarGroup6.Name = "RadRibbonBarGroup6"
        Me.RadRibbonBarGroup6.StretchHorizontally = True
        Me.RadRibbonBarGroup6.Text = "Conexion Remota"
        '
        'btnRDP
        '
        Me.btnRDP.AccessibleDescription = "Conexiones"
        Me.btnRDP.AccessibleName = "Conexiones"
        Me.btnRDP.Image = Global.Erp.My.Resources.Resources.computers_connexion
        Me.btnRDP.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnRDP.Name = "btnRDP"
        Me.btnRDP.Text = "Conexión Remota"
        Me.btnRDP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadRibbonBarGroup9
        '
        Me.RadRibbonBarGroup9.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnSyncDB})
        Me.RadRibbonBarGroup9.Name = "RadRibbonBarGroup9"
        Me.RadRibbonBarGroup9.Text = "Sync DB"
        '
        'btnSyncDB
        '
        Me.btnSyncDB.Image = Global.Erp.My.Resources.Resources.database_update48x48
        Me.btnSyncDB.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSyncDB.Name = "btnSyncDB"
        Me.btnSyncDB.Text = "Sincronizar"
        Me.btnSyncDB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tbUser
        '
        Me.tbUser.IsSelected = False
        Me.tbUser.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadRibbonBarGroup1, Me.RadRibbonBarGroup4})
        Me.tbUser.Name = "tbUser"
        Me.tbUser.Text = "Usuarios"
        Me.tbUser.UseMnemonic = False
        '
        'RadRibbonBarGroup1
        '
        Me.RadRibbonBarGroup1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnUsuarios, Me.btnGrupos})
        Me.RadRibbonBarGroup1.Name = "RadRibbonBarGroup1"
        Me.RadRibbonBarGroup1.Text = "Usuarios"
        '
        'btnUsuarios
        '
        Me.btnUsuarios.Image = Global.Erp.My.Resources.Resources.employee_man48x48
        Me.btnUsuarios.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnUsuarios.Name = "btnUsuarios"
        Me.btnUsuarios.Text = "Usuarios"
        Me.btnUsuarios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnGrupos
        '
        Me.btnGrupos.Image = Global.Erp.My.Resources.Resources.employees48s48
        Me.btnGrupos.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnGrupos.Name = "btnGrupos"
        Me.btnGrupos.Text = "Grupos"
        Me.btnGrupos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnGrupos.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'RadRibbonBarGroup4
        '
        Me.RadRibbonBarGroup4.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnWorkGroup, Me.RadButtonElement2})
        Me.RadRibbonBarGroup4.Name = "RadRibbonBarGroup4"
        Me.RadRibbonBarGroup4.Text = "Pantallas"
        '
        'btnWorkGroup
        '
        Me.btnWorkGroup.AccessibleDescription = "RadButtonElement1"
        Me.btnWorkGroup.AccessibleName = "RadButtonElement1"
        Me.btnWorkGroup.Image = Global.Erp.My.Resources.Resources.employees_repair48x48
        Me.btnWorkGroup.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnWorkGroup.Name = "btnWorkGroup"
        Me.btnWorkGroup.Text = "WorkGroup"
        Me.btnWorkGroup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadButtonElement2
        '
        Me.RadButtonElement2.Name = "RadButtonElement2"
        Me.RadButtonElement2.Text = "RadButtonElement2"
        Me.RadButtonElement2.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'RibbonTab1
        '
        Me.RibbonTab1.IsSelected = False
        Me.RibbonTab1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadRibbonBarGroup5})
        Me.RibbonTab1.Name = "RibbonTab1"
        Me.RibbonTab1.Text = "Infrastructura"
        Me.RibbonTab1.UseMnemonic = False
        '
        'RadRibbonBarGroup5
        '
        Me.RadRibbonBarGroup5.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnSistema, Me.btnArquitectura})
        Me.RadRibbonBarGroup5.Name = "RadRibbonBarGroup5"
        Me.RadRibbonBarGroup5.Text = "Sistemas Operativos"
        '
        'btnSistema
        '
        Me.btnSistema.Image = Global.Erp.My.Resources.Resources.hard_disk48x48
        Me.btnSistema.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSistema.Name = "btnSistema"
        Me.btnSistema.Text = "Sistema"
        Me.btnSistema.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnArquitectura
        '
        Me.btnArquitectura.Image = Global.Erp.My.Resources.Resources.cpu_front48x48
        Me.btnArquitectura.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnArquitectura.Name = "btnArquitectura"
        Me.btnArquitectura.Text = "Arquitectura"
        Me.btnArquitectura.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RibbonTab2
        '
        Me.RibbonTab2.IsSelected = False
        Me.RibbonTab2.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadRibbonBarGroup7})
        Me.RibbonTab2.Name = "RibbonTab2"
        Me.RibbonTab2.Text = "Inventarios"
        Me.RibbonTab2.UseMnemonic = False
        '
        'RadRibbonBarGroup7
        '
        Me.RadRibbonBarGroup7.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnCertificados})
        Me.RadRibbonBarGroup7.Name = "RadRibbonBarGroup7"
        Me.RadRibbonBarGroup7.Text = "Certificados"
        '
        'btnCertificados
        '
        Me.btnCertificados.AccessibleDescription = "RadButtonElement1"
        Me.btnCertificados.AccessibleName = "RadButtonElement1"
        Me.btnCertificados.Image = Global.Erp.My.Resources.Resources.certificate
        Me.btnCertificados.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnCertificados.Name = "btnCertificados"
        Me.btnCertificados.Text = "Certificados"
        Me.btnCertificados.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RibbonTab3
        '
        Me.RibbonTab3.IsSelected = False
        Me.RibbonTab3.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadRibbonBarGroup8})
        Me.RibbonTab3.Name = "RibbonTab3"
        Me.RibbonTab3.Text = "Cronograma"
        Me.RibbonTab3.UseMnemonic = False
        Me.RibbonTab3.Visibility = Telerik.WinControls.ElementVisibility.Collapsed
        '
        'RadRibbonBarGroup8
        '
        Me.RadRibbonBarGroup8.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnCalendar})
        Me.RadRibbonBarGroup8.Name = "RadRibbonBarGroup8"
        Me.RadRibbonBarGroup8.Text = "Calendario"
        '
        'btnCalendar
        '
        Me.btnCalendar.Image = Global.Erp.My.Resources.Resources.calendar48x48
        Me.btnCalendar.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnCalendar.Name = "btnCalendar"
        Me.btnCalendar.Text = "Calendario"
        Me.btnCalendar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.Image = Global.Erp.My.Resources.Resources.datacentro
        Me.PictureBox1.Location = New System.Drawing.Point(718, 63)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(131, 51)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'btnChangePassword
        '
        Me.btnChangePassword.Alignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnChangePassword.AutoSize = False
        Me.btnChangePassword.Bounds = New System.Drawing.Rectangle(0, 0, 220, 26)
        Me.btnChangePassword.Image = Global.Erp.My.Resources.Resources.key_employee20x20
        Me.btnChangePassword.Name = "btnChangePassword"
        Me.btnChangePassword.Text = "Cambio de Password"
        Me.btnChangePassword.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnConfig
        '
        Me.btnConfig.AutoSize = False
        Me.btnConfig.Bounds = New System.Drawing.Rectangle(0, 0, 220, 26)
        Me.btnConfig.Image = Global.Erp.My.Resources.Resources.settings_options16x16
        Me.btnConfig.Name = "btnConfig"
        Me.btnConfig.Text = "Configuracion"
        '
        'btnAbout
        '
        Me.btnAbout.Alignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAbout.AutoSize = False
        Me.btnAbout.Bounds = New System.Drawing.Rectangle(0, 0, 220, 26)
        Me.btnAbout.Image = Global.Erp.My.Resources.Resources.info20x20
        Me.btnAbout.Margin = New System.Windows.Forms.Padding(0)
        Me.btnAbout.Name = "btnAbout"
        Me.btnAbout.Padding = New System.Windows.Forms.Padding(0)
        Me.btnAbout.Text = "Acerca de..."
        Me.btnAbout.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnSalir
        '
        Me.btnSalir.Alignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSalir.AutoSize = False
        Me.btnSalir.Bounds = New System.Drawing.Rectangle(0, 0, 220, 26)
        Me.btnSalir.Image = Global.Erp.My.Resources.Resources.close_window20x20
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSalir.TextOrientation = System.Windows.Forms.Orientation.Horizontal
        '
        'MDI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(867, 524)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadRibbonBar)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadRibbonBarBackstageView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Nothing
        Me.MinimumSize = New System.Drawing.Size(875, 440)
        Me.Name = "MDI"
        Me.Text = "Gestion de TI"
        Me.ThemeName = "TelerikMetroBlue"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadRibbonBar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadRibbonBar.ResumeLayout(False)
        CType(Me.RadRibbonBarBackstageView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents TelerikMetroBlueTheme1 As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents tbPassword As Telerik.WinControls.UI.RibbonTab
    Friend WithEvents rbgPassword As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents RadRibbonBarGroup2 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents tbUser As Telerik.WinControls.UI.RibbonTab
    Friend WithEvents RadRibbonBarGroup1 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnPassword As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnNuevoServer As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnProveedor As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnAgregaAcceso As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnUsuarios As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnGrupos As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RadRibbonBarGroup4 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents RadRibbonBarGroup3 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnWorkGroup As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RadButtonElement2 As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RadRibbonBarBackstageView1 As Telerik.WinControls.UI.RadRibbonBarBackstageView
    Friend WithEvents RadRibbonBar As Telerik.WinControls.UI.RadRibbonBar
    Friend WithEvents btnChangePassword As Telerik.WinControls.UI.RadMenuButtonItem
    Friend WithEvents btnAbout As Telerik.WinControls.UI.RadMenuButtonItem
    Friend WithEvents btnSalir As Telerik.WinControls.UI.RadMenuButtonItem
    Friend WithEvents lblVersion As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RibbonTab1 As Telerik.WinControls.UI.RibbonTab
    Friend WithEvents RadRibbonBarGroup5 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnSistema As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents btnArquitectura As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents pgbIdle As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents btnConfig As Telerik.WinControls.UI.RadMenuButtonItem
    Friend WithEvents RadRibbonBarGroup6 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnRDP As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RibbonTab2 As Telerik.WinControls.UI.RibbonTab
    Friend WithEvents RadRibbonBarGroup7 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnCertificados As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RibbonTab3 As Telerik.WinControls.UI.RibbonTab
    Friend WithEvents RadRibbonBarGroup8 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnCalendar As Telerik.WinControls.UI.RadButtonElement
    Friend WithEvents RadRibbonBarGroup9 As Telerik.WinControls.UI.RadRibbonBarGroup
    Friend WithEvents btnSyncDB As Telerik.WinControls.UI.RadButtonElement
End Class
