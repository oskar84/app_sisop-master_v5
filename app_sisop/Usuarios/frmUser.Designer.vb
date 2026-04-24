<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUser))
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.txtUsuario = New Telerik.WinControls.UI.RadTextBox()
        Me.txtNombre = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPassword = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPassword2 = New Telerik.WinControls.UI.RadTextBox()
        Me.txtMail = New Telerik.WinControls.UI.RadMaskedEditBox()
        Me.cmbGrupo = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.txtGrupo = New Telerik.WinControls.UI.RadAutoCompleteBox()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.RadGroupBox2 = New Telerik.WinControls.UI.RadGroupBox()
        Me.ErrorPro = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.btnBloqueado = New Telerik.WinControls.UI.RadToggleButton()
        Me.btnActivo = New Telerik.WinControls.UI.RadToggleButton()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNombre, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassword2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbGrupo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.txtGrupo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox2.SuspendLayout()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnBloqueado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnActivo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(11, 14)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(47, 18)
        Me.RadLabel1.TabIndex = 0
        Me.RadLabel1.Text = "Usuario:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(11, 64)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(50, 18)
        Me.RadLabel2.TabIndex = 1
        Me.RadLabel2.Text = "Nombre:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(11, 7)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel3.TabIndex = 2
        Me.RadLabel3.Text = "Password:"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(185, 7)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel4.TabIndex = 3
        Me.RadLabel4.Text = "Password:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(185, 14)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(43, 18)
        Me.RadLabel5.TabIndex = 4
        Me.RadLabel5.Text = "Correo:"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(185, 64)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(25, 18)
        Me.RadLabel6.TabIndex = 5
        Me.RadLabel6.Text = "Rol:"
        '
        'txtUsuario
        '
        Me.txtUsuario.Location = New System.Drawing.Point(11, 32)
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.NullText = "Ej. Jperez"
        Me.txtUsuario.Size = New System.Drawing.Size(142, 20)
        Me.txtUsuario.TabIndex = 0
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(11, 82)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.NullText = "Ej. Juan Perez"
        Me.txtNombre.Size = New System.Drawing.Size(142, 20)
        Me.txtNombre.TabIndex = 2
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(11, 24)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.NullText = "Password"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtPassword.Size = New System.Drawing.Size(142, 20)
        Me.txtPassword.TabIndex = 0
        '
        'txtPassword2
        '
        Me.txtPassword2.Location = New System.Drawing.Point(185, 24)
        Me.txtPassword2.Name = "txtPassword2"
        Me.txtPassword2.NullText = "Confirmar Password"
        Me.txtPassword2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtPassword2.Size = New System.Drawing.Size(154, 20)
        Me.txtPassword2.TabIndex = 1
        '
        'txtMail
        '
        Me.txtMail.Location = New System.Drawing.Point(185, 32)
        Me.txtMail.MaskType = Telerik.WinControls.UI.MaskType.EMail
        Me.txtMail.Name = "txtMail"
        Me.txtMail.NullText = "Ej. jperez@bi.com.gt"
        Me.txtMail.Size = New System.Drawing.Size(154, 20)
        Me.txtMail.TabIndex = 1
        Me.txtMail.TabStop = False
        '
        'cmbGrupo
        '
        Me.cmbGrupo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbGrupo.Location = New System.Drawing.Point(185, 82)
        Me.cmbGrupo.Name = "cmbGrupo"
        Me.cmbGrupo.NullText = "Grupo"
        Me.cmbGrupo.Size = New System.Drawing.Size(154, 20)
        Me.cmbGrupo.TabIndex = 3
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.txtGrupo)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel1)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel10)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel2)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel5)
        Me.RadGroupBox1.Controls.Add(Me.cmbGrupo)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel6)
        Me.RadGroupBox1.Controls.Add(Me.txtMail)
        Me.RadGroupBox1.Controls.Add(Me.txtUsuario)
        Me.RadGroupBox1.Controls.Add(Me.txtNombre)
        Me.RadGroupBox1.HeaderText = ""
        Me.RadGroupBox1.Location = New System.Drawing.Point(12, 2)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(350, 184)
        Me.RadGroupBox1.TabIndex = 14
        '
        'txtGrupo
        '
        Me.txtGrupo.Location = New System.Drawing.Point(11, 126)
        Me.txtGrupo.Multiline = True
        Me.txtGrupo.Name = "txtGrupo"
        Me.txtGrupo.NullText = "Grupos de trabajo"
        Me.txtGrupo.Size = New System.Drawing.Size(328, 44)
        Me.txtGrupo.TabIndex = 23
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(11, 108)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(92, 18)
        Me.RadLabel10.TabIndex = 24
        Me.RadLabel10.Text = "Grupo de trabajo"
        Me.RadLabel10.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'RadGroupBox2
        '
        Me.RadGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox2.Controls.Add(Me.RadLabel3)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel4)
        Me.RadGroupBox2.Controls.Add(Me.txtPassword)
        Me.RadGroupBox2.Controls.Add(Me.txtPassword2)
        Me.RadGroupBox2.HeaderText = ""
        Me.RadGroupBox2.Location = New System.Drawing.Point(12, 192)
        Me.RadGroupBox2.Name = "RadGroupBox2"
        Me.RadGroupBox2.Size = New System.Drawing.Size(350, 51)
        Me.RadGroupBox2.TabIndex = 15
        '
        'ErrorPro
        '
        Me.ErrorPro.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.ErrorPro.ContainerControl = Me
        Me.ErrorPro.Icon = CType(resources.GetObject("ErrorPro.Icon"), System.Drawing.Icon)
        '
        'btnBloqueado
        '
        Me.btnBloqueado.Image = Global.Erp.My.Resources.Resources.employee_man_unlock16x16
        Me.btnBloqueado.Location = New System.Drawing.Point(12, 249)
        Me.btnBloqueado.Name = "btnBloqueado"
        Me.btnBloqueado.Size = New System.Drawing.Size(103, 24)
        Me.btnBloqueado.TabIndex = 0
        Me.btnBloqueado.Text = "Desbloqueado"
        Me.btnBloqueado.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnActivo
        '
        Me.btnActivo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.btnActivo.Image = Global.Erp.My.Resources.Resources.employee_man16x16
        Me.btnActivo.Location = New System.Drawing.Point(290, 249)
        Me.btnActivo.Name = "btnActivo"
        Me.btnActivo.Size = New System.Drawing.Size(72, 24)
        Me.btnActivo.TabIndex = 1
        Me.btnActivo.Text = "Activo"
        Me.btnActivo.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnActivo.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(205, 294)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(86, 294)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "Grabar"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'FrmUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(374, 331)
        Me.Controls.Add(Me.btnBloqueado)
        Me.Controls.Add(Me.btnActivo)
        Me.Controls.Add(Me.RadGroupBox2)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUser"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Usuario"
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNombre, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassword, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassword2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbGrupo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.txtGrupo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox2.ResumeLayout(False)
        Me.RadGroupBox2.PerformLayout()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnBloqueado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnActivo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtUsuario As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtNombre As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPassword As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPassword2 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtMail As Telerik.WinControls.UI.RadMaskedEditBox
    Friend WithEvents cmbGrupo As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents RadGroupBox2 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents btnActivo As Telerik.WinControls.UI.RadToggleButton
    Friend WithEvents ErrorPro As System.Windows.Forms.ErrorProvider
    Friend WithEvents btnBloqueado As Telerik.WinControls.UI.RadToggleButton
    Friend WithEvents txtGrupo As Telerik.WinControls.UI.RadAutoCompleteBox
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
End Class

