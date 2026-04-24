<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCalendarInstall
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
        Dim SchedulerDailyPrintStyle1 As Telerik.WinControls.UI.SchedulerDailyPrintStyle = New Telerik.WinControls.UI.SchedulerDailyPrintStyle()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarTextBox1 = New Telerik.WinControls.UI.CommandBarTextBox()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.dtgCertificate = New Telerik.WinControls.UI.MasterGridViewTemplate()
        Me.RCalendar = New Telerik.WinControls.UI.RadCalendar()
        Me.RadSchedulerNavigator1 = New Telerik.WinControls.UI.RadSchedulerNavigator()
        Me.rScheduler = New Telerik.WinControls.UI.RadScheduler()
        Me.btnAddCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnEditCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnDeleteCert = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton1 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton2 = New Telerik.WinControls.UI.CommandBarButton()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgCertificate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RCalendar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadSchedulerNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rScheduler, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.RadCommandBar1.Size = New System.Drawing.Size(1018, 30)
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnAddCert, Me.btnEditCert, Me.btnDeleteCert, Me.CommandBarButton1, Me.CommandBarTextBox1, Me.CommandBarButton2})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'CommandBarTextBox1
        '
        Me.CommandBarTextBox1.Alignment = System.Drawing.ContentAlignment.MiddleRight
        Me.CommandBarTextBox1.AutoSize = False
        Me.CommandBarTextBox1.Bounds = New System.Drawing.Rectangle(0, 0, 200, 26)
        Me.CommandBarTextBox1.DisplayName = "CommandBarTextBox1"
        Me.CommandBarTextBox1.Name = "CommandBarTextBox1"
        Me.CommandBarTextBox1.RightToLeft = True
        Me.CommandBarTextBox1.Text = ""
        Me.CommandBarTextBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        '
        'dtgCertificate
        '
        Me.dtgCertificate.AllowAddNewRow = False
        Me.dtgCertificate.AllowDeleteRow = False
        Me.dtgCertificate.AllowDragToGroup = False
        Me.dtgCertificate.AllowEditRow = False
        Me.dtgCertificate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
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
        Me.dtgCertificate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewTextBoxColumn3, GridViewTextBoxColumn4, GridViewTextBoxColumn5, GridViewTextBoxColumn6, GridViewCommandColumn1})
        Me.dtgCertificate.EnableGrouping = False
        Me.dtgCertificate.ShowRowHeaderColumn = False
        Me.dtgCertificate.ViewDefinition = TableViewDefinition1
        '
        'RCalendar
        '
        Me.RCalendar.AllowMultipleView = True
        Me.RCalendar.Dock = System.Windows.Forms.DockStyle.Left
        Me.RCalendar.Location = New System.Drawing.Point(0, 30)
        Me.RCalendar.MultiViewRows = 3
        Me.RCalendar.Name = "RCalendar"
        Me.RCalendar.Size = New System.Drawing.Size(257, 593)
        Me.RCalendar.TabIndex = 7
        Me.RCalendar.Text = "RadCalendar1"
        '
        'RadSchedulerNavigator1
        '
        Me.RadSchedulerNavigator1.AssociatedScheduler = Me.rScheduler
        Me.RadSchedulerNavigator1.DateFormat = "yyyy/MM/dd"
        Me.RadSchedulerNavigator1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadSchedulerNavigator1.Location = New System.Drawing.Point(257, 30)
        Me.RadSchedulerNavigator1.Name = "RadSchedulerNavigator1"
        Me.RadSchedulerNavigator1.NavigationStepType = Telerik.WinControls.UI.NavigationStepTypes.Day
        '
        '
        '
        Me.RadSchedulerNavigator1.RootElement.StretchVertically = False
        Me.RadSchedulerNavigator1.Size = New System.Drawing.Size(761, 77)
        Me.RadSchedulerNavigator1.TabIndex = 8
        Me.RadSchedulerNavigator1.Text = "RadSchedulerNavigator1"
        '
        'rScheduler
        '
        Me.rScheduler.AllowAppointmentCreateInline = False
        Me.rScheduler.AllowCopyPaste = Telerik.WinControls.UI.CopyPasteMode.Disallow
        Me.rScheduler.AllowDrop = True
        Me.rScheduler.AppointmentTitleFormat = Nothing
        Me.rScheduler.Culture = New System.Globalization.CultureInfo("es-GT")
        Me.rScheduler.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rScheduler.Location = New System.Drawing.Point(257, 107)
        Me.rScheduler.Name = "rScheduler"
        SchedulerDailyPrintStyle1.AppointmentFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SchedulerDailyPrintStyle1.DateEndRange = New Date(2017, 1, 8, 0, 0, 0, 0)
        SchedulerDailyPrintStyle1.DateHeadingFont = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        SchedulerDailyPrintStyle1.DateStartRange = New Date(2017, 1, 3, 0, 0, 0, 0)
        SchedulerDailyPrintStyle1.PageHeadingFont = New System.Drawing.Font("Microsoft Sans Serif", 22.0!, System.Drawing.FontStyle.Bold)
        Me.rScheduler.PrintStyle = SchedulerDailyPrintStyle1
        Me.rScheduler.Size = New System.Drawing.Size(761, 516)
        Me.rScheduler.TabIndex = 9
        Me.rScheduler.Text = "RadScheduler1"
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
        'CommandBarButton2
        '
        Me.CommandBarButton2.Alignment = System.Drawing.ContentAlignment.MiddleRight
        Me.CommandBarButton2.DisplayName = "CommandBarButton2"
        Me.CommandBarButton2.Image = Global.Erp.My.Resources.Resources.zoom16x16
        Me.CommandBarButton2.Name = "CommandBarButton2"
        Me.CommandBarButton2.RightToLeft = False
        Me.CommandBarButton2.Text = "CommandBarButton2"
        '
        'frmCalendarInstall
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1018, 623)
        Me.Controls.Add(Me.rScheduler)
        Me.Controls.Add(Me.RadSchedulerNavigator1)
        Me.Controls.Add(Me.RCalendar)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.KeyPreview = True
        Me.Name = "frmCalendarInstall"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.Text = " "
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgCertificate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RCalendar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadSchedulerNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rScheduler, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarButton1 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents dtgCertificate As Telerik.WinControls.UI.MasterGridViewTemplate
    Friend WithEvents RCalendar As Telerik.WinControls.UI.RadCalendar
    Friend WithEvents RadSchedulerNavigator1 As Telerik.WinControls.UI.RadSchedulerNavigator
    Friend WithEvents rScheduler As Telerik.WinControls.UI.RadScheduler
    Friend WithEvents CommandBarTextBox1 As Telerik.WinControls.UI.CommandBarTextBox
    Friend WithEvents CommandBarButton2 As Telerik.WinControls.UI.CommandBarButton
End Class

