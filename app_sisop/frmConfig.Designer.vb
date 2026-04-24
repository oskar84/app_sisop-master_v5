<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConfig
    Inherits Telerik.WinControls.UI.RadForm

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
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.txtTime = New Telerik.WinControls.UI.RadSpinEditor()
        Me.chkTimeActive = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.RadGroupBox2 = New Telerik.WinControls.UI.RadGroupBox()
        Me.radFrmRDP = New Telerik.WinControls.UI.RadRadioButton()
        Me.radFrmMDI = New Telerik.WinControls.UI.RadRadioButton()
        Me.Office2010BlackTheme1 = New Telerik.WinControls.Themes.Office2010BlackTheme()
        Me.Office2010BlackTheme2 = New Telerik.WinControls.Themes.Office2010BlackTheme()
        Me.RadGroupBox3 = New Telerik.WinControls.UI.RadGroupBox()
        Me.lblHora = New Telerik.WinControls.UI.RadLabel()
        Me.chkMiercoles = New Telerik.WinControls.UI.RadCheckBox()
        Me.dtpHour = New Telerik.WinControls.UI.RadTimePicker()
        Me.chkViernes = New Telerik.WinControls.UI.RadCheckBox()
        Me.chkJueves = New Telerik.WinControls.UI.RadCheckBox()
        Me.chkMartes = New Telerik.WinControls.UI.RadCheckBox()
        Me.chkLunes = New Telerik.WinControls.UI.RadCheckBox()
        Me.chkDBSync = New Telerik.WinControls.UI.RadCheckBox()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.txtTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkTimeActive, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox2.SuspendLayout()
        CType(Me.radFrmRDP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.radFrmMDI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox3.SuspendLayout()
        CType(Me.lblHora, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkMiercoles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpHour, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkViernes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkJueves, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkMartes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkLunes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkDBSync, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.txtTime)
        Me.RadGroupBox1.Controls.Add(Me.chkTimeActive)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel1)
        Me.RadGroupBox1.HeaderText = "Inactividad"
        Me.RadGroupBox1.Location = New System.Drawing.Point(41, 13)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(203, 89)
        Me.RadGroupBox1.TabIndex = 0
        Me.RadGroupBox1.Text = "Inactividad"
        '
        'txtTime
        '
        Me.txtTime.Location = New System.Drawing.Point(77, 44)
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Size = New System.Drawing.Size(100, 20)
        Me.txtTime.TabIndex = 2
        Me.txtTime.TabStop = False
        '
        'chkTimeActive
        '
        Me.chkTimeActive.Location = New System.Drawing.Point(6, 22)
        Me.chkTimeActive.Name = "chkTimeActive"
        Me.chkTimeActive.Size = New System.Drawing.Size(51, 18)
        Me.chkTimeActive.TabIndex = 0
        Me.chkTimeActive.Text = "Activo"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(5, 46)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel1.TabIndex = 1
        Me.RadLabel1.Text = "Tiempo (m):"
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(257, 202)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 14
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(137, 202)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 13
        Me.btnOk.Text = "Grabar"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'RadGroupBox2
        '
        Me.RadGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox2.Controls.Add(Me.radFrmRDP)
        Me.RadGroupBox2.Controls.Add(Me.radFrmMDI)
        Me.RadGroupBox2.HeaderText = "Formulario de Inicio"
        Me.RadGroupBox2.Location = New System.Drawing.Point(39, 108)
        Me.RadGroupBox2.Name = "RadGroupBox2"
        Me.RadGroupBox2.Size = New System.Drawing.Size(203, 78)
        Me.RadGroupBox2.TabIndex = 15
        Me.RadGroupBox2.Text = "Formulario de Inicio"
        '
        'radFrmRDP
        '
        Me.radFrmRDP.Location = New System.Drawing.Point(17, 45)
        Me.radFrmRDP.Name = "radFrmRDP"
        Me.radFrmRDP.Size = New System.Drawing.Size(122, 18)
        Me.radFrmRDP.TabIndex = 1
        Me.radFrmRDP.Text = "Conexiones remotas"
        '
        'radFrmMDI
        '
        Me.radFrmMDI.Location = New System.Drawing.Point(17, 21)
        Me.radFrmMDI.Name = "radFrmMDI"
        Me.radFrmMDI.Size = New System.Drawing.Size(105, 18)
        Me.radFrmMDI.TabIndex = 0
        Me.radFrmMDI.Text = "Pantalla Principal"
        '
        'RadGroupBox3
        '
        Me.RadGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox3.Controls.Add(Me.lblHora)
        Me.RadGroupBox3.Controls.Add(Me.chkMiercoles)
        Me.RadGroupBox3.Controls.Add(Me.dtpHour)
        Me.RadGroupBox3.Controls.Add(Me.chkViernes)
        Me.RadGroupBox3.Controls.Add(Me.chkJueves)
        Me.RadGroupBox3.Controls.Add(Me.chkMartes)
        Me.RadGroupBox3.Controls.Add(Me.chkLunes)
        Me.RadGroupBox3.Controls.Add(Me.chkDBSync)
        Me.RadGroupBox3.HeaderText = "Sincronizacion DB"
        Me.RadGroupBox3.Location = New System.Drawing.Point(250, 13)
        Me.RadGroupBox3.Name = "RadGroupBox3"
        Me.RadGroupBox3.Size = New System.Drawing.Size(203, 173)
        Me.RadGroupBox3.TabIndex = 16
        Me.RadGroupBox3.Text = "Sincronizacion DB"
        '
        'lblHora
        '
        Me.lblHora.Enabled = False
        Me.lblHora.Location = New System.Drawing.Point(20, 134)
        Me.lblHora.Name = "lblHora"
        Me.lblHora.Size = New System.Drawing.Size(33, 18)
        Me.lblHora.TabIndex = 6
        Me.lblHora.Text = "Hora:"
        '
        'chkMiercoles
        '
        Me.chkMiercoles.Enabled = False
        Me.chkMiercoles.Location = New System.Drawing.Point(20, 84)
        Me.chkMiercoles.Name = "chkMiercoles"
        Me.chkMiercoles.Size = New System.Drawing.Size(68, 18)
        Me.chkMiercoles.TabIndex = 4
        Me.chkMiercoles.Text = "Miercoles"
        '
        'dtpHour
        '
        Me.dtpHour.Enabled = False
        Me.dtpHour.Location = New System.Drawing.Point(59, 132)
        Me.dtpHour.MaxValue = New Date(9999, 12, 31, 23, 59, 59, 0)
        Me.dtpHour.MinValue = New Date(CType(0, Long))
        Me.dtpHour.Name = "dtpHour"
        Me.dtpHour.Size = New System.Drawing.Size(100, 20)
        Me.dtpHour.TabIndex = 5
        Me.dtpHour.TabStop = False
        Me.dtpHour.Text = "RadTimePicker1"
        Me.dtpHour.Value = New Date(2017, 3, 1, 12, 58, 5, 335)
        '
        'chkViernes
        '
        Me.chkViernes.Enabled = False
        Me.chkViernes.Location = New System.Drawing.Point(20, 108)
        Me.chkViernes.Name = "chkViernes"
        Me.chkViernes.Size = New System.Drawing.Size(57, 18)
        Me.chkViernes.TabIndex = 3
        Me.chkViernes.Text = "Viernes"
        '
        'chkJueves
        '
        Me.chkJueves.Enabled = False
        Me.chkJueves.Location = New System.Drawing.Point(98, 84)
        Me.chkJueves.Name = "chkJueves"
        Me.chkJueves.Size = New System.Drawing.Size(53, 18)
        Me.chkJueves.TabIndex = 3
        Me.chkJueves.Text = "Jueves"
        '
        'chkMartes
        '
        Me.chkMartes.Enabled = False
        Me.chkMartes.Location = New System.Drawing.Point(98, 59)
        Me.chkMartes.Name = "chkMartes"
        Me.chkMartes.Size = New System.Drawing.Size(55, 18)
        Me.chkMartes.TabIndex = 3
        Me.chkMartes.Text = "Martes"
        '
        'chkLunes
        '
        Me.chkLunes.Enabled = False
        Me.chkLunes.Location = New System.Drawing.Point(20, 59)
        Me.chkLunes.Name = "chkLunes"
        Me.chkLunes.Size = New System.Drawing.Size(49, 18)
        Me.chkLunes.TabIndex = 2
        Me.chkLunes.Text = "Lunes"
        '
        'chkDBSync
        '
        Me.chkDBSync.Location = New System.Drawing.Point(20, 21)
        Me.chkDBSync.Name = "chkDBSync"
        Me.chkDBSync.Size = New System.Drawing.Size(51, 18)
        Me.chkDBSync.TabIndex = 1
        Me.chkDBSync.Text = "Activo"
        '
        'FrmConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(472, 248)
        Me.Controls.Add(Me.RadGroupBox3)
        Me.Controls.Add(Me.RadGroupBox2)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(293, 209)
        Me.Name = "FrmConfig"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(0, 0)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuracion"
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.txtTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkTimeActive, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox2.ResumeLayout(False)
        Me.RadGroupBox2.PerformLayout()
        CType(Me.radFrmRDP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.radFrmMDI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox3.ResumeLayout(False)
        Me.RadGroupBox3.PerformLayout()
        CType(Me.lblHora, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkMiercoles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpHour, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkViernes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkJueves, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkMartes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkLunes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkDBSync, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents chkTimeActive As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtTime As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadGroupBox2 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents radFrmRDP As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents radFrmMDI As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents Office2010BlackTheme1 As Telerik.WinControls.Themes.Office2010BlackTheme
    Friend WithEvents Office2010BlackTheme2 As Telerik.WinControls.Themes.Office2010BlackTheme
    Friend WithEvents RadGroupBox3 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents chkDBSync As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkMiercoles As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkViernes As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkJueves As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkMartes As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkLunes As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents dtpHour As Telerik.WinControls.UI.RadTimePicker
    Friend WithEvents lblHora As Telerik.WinControls.UI.RadLabel
End Class

