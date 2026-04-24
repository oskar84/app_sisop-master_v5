<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frmlogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frmlogin))
        Me.TelerikMetroBlueTheme1 = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.txtUser = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPassword = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.lblVersion = New Telerik.WinControls.UI.RadLabelElement()
        Me.ErrorPro = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.lblMessage = New Telerik.WinControls.UI.RadLabel()
        Me.RadSeparator1 = New Telerik.WinControls.UI.RadSeparator()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.TelerikMetroBlueTheme2 = New Telerik.WinControls.Themes.TelerikMetroBlueTheme()
        Me.TelerikMetroTheme1 = New Telerik.WinControls.Themes.TelerikMetroTheme()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.sbtnSettings = New Telerik.WinControls.UI.RadSplitButton()
        Me.btnResetPass = New Telerik.WinControls.UI.RadMenuItem()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.imgCheckServer = New Telerik.WinControls.UI.RadImageButtonElement()
        CType(Me.txtUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblMessage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadSeparator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sbtnSettings, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtUser
        '
        Me.txtUser.Enabled = False
        Me.txtUser.Location = New System.Drawing.Point(340, 98)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.NullText = "Usuario"
        Me.txtUser.Size = New System.Drawing.Size(138, 20)
        Me.txtUser.TabIndex = 0
        '
        'txtPassword
        '
        Me.txtPassword.Enabled = False
        Me.txtPassword.Location = New System.Drawing.Point(340, 123)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.NullText = "Password"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtPassword.Size = New System.Drawing.Size(138, 20)
        Me.txtPassword.TabIndex = 1
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(285, 99)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(48, 16)
        Me.RadLabel1.TabIndex = 6
        Me.RadLabel1.Text = "Usuario:"
        Me.RadLabel1.ThemeName = "TelerikMetroBlue"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(276, 124)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(59, 16)
        Me.RadLabel2.TabIndex = 7
        Me.RadLabel2.Text = "Password:"
        Me.RadLabel2.ThemeName = "TelerikMetroBlue"
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.lblVersion, Me.imgCheckServer})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 186)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(500, 25)
        Me.RadStatusStrip1.TabIndex = 8
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        Me.RadStatusStrip1.ThemeName = "TelerikMetroBlue"
        '
        'lblVersion
        '
        Me.lblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblVersion.Name = "lblVersion"
        Me.RadStatusStrip1.SetSpring(Me.lblVersion, False)
        Me.lblVersion.Text = "Version:"
        Me.lblVersion.TextWrap = True
        '
        'ErrorPro
        '
        Me.ErrorPro.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.ErrorPro.ContainerControl = Me
        Me.ErrorPro.Icon = CType(resources.GetObject("ErrorPro.Icon"), System.Drawing.Icon)
        '
        'lblMessage
        '
        Me.lblMessage.AutoSize = False
        Me.lblMessage.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblMessage.ForeColor = System.Drawing.Color.Brown
        Me.lblMessage.Location = New System.Drawing.Point(254, 68)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(246, 26)
        Me.lblMessage.TabIndex = 10
        Me.lblMessage.Text = "Mensaje de Error"
        Me.lblMessage.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RadSeparator1
        '
        Me.RadSeparator1.Location = New System.Drawing.Point(245, -8)
        Me.RadSeparator1.Name = "RadSeparator1"
        Me.RadSeparator1.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.RadSeparator1.ShowShadow = False
        Me.RadSeparator1.Size = New System.Drawing.Size(10, 191)
        Me.RadSeparator1.TabIndex = 11
        Me.RadSeparator1.Text = "RadSeparator1"
        Me.RadSeparator1.ThemeName = "TelerikMetroBlue"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'RadLabel3
        '
        Me.RadLabel3.AutoSize = False
        Me.RadLabel3.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel3.Location = New System.Drawing.Point(0, 124)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(248, 54)
        Me.RadLabel3.TabIndex = 14
        Me.RadLabel3.Text = "<html>Gestion de TI</html>"
        Me.RadLabel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.RadLabel3.ThemeName = "TelerikMetroBlue"
        '
        'Timer2
        '
        Me.Timer2.Interval = 5000
        '
        'sbtnSettings
        '
        Me.sbtnSettings.Image = Global.Erp.My.Resources.Resources.settings_options16x16
        Me.sbtnSettings.Items.AddRange(New Telerik.WinControls.RadItem() {Me.btnResetPass})
        Me.sbtnSettings.Location = New System.Drawing.Point(421, 0)
        Me.sbtnSettings.Name = "sbtnSettings"
        Me.sbtnSettings.Size = New System.Drawing.Size(35, 24)
        Me.sbtnSettings.TabIndex = 15
        Me.sbtnSettings.ThemeName = "TelerikMetroBlue"
        '
        'btnResetPass
        '
        Me.btnResetPass.Image = Global.Erp.My.Resources.Resources.employee_man_lock16x16
        Me.btnResetPass.Name = "btnResetPass"
        Me.btnResetPass.Text = "Reiniciar Password"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Erp.My.Resources.Resources.datacentro
        Me.PictureBox2.Location = New System.Drawing.Point(0, 24)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(248, 94)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 13
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Erp.My.Resources.Resources.employee_man
        Me.PictureBox1.Location = New System.Drawing.Point(352, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(63, 64)
        Me.PictureBox1.TabIndex = 12
        Me.PictureBox1.TabStop = False
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(397, 153)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Enabled = False
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(278, 153)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "Ok"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'imgCheckServer
        '
        Me.imgCheckServer.Image = Global.Erp.My.Resources.Resources.delete_button_error16x16
        Me.imgCheckServer.ImageAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.imgCheckServer.Name = "imgCheckServer"
        Me.imgCheckServer.RightToLeft = True
        Me.RadStatusStrip1.SetSpring(Me.imgCheckServer, True)
        Me.imgCheckServer.StretchHorizontally = False
        Me.imgCheckServer.StretchVertically = True
        Me.imgCheckServer.Text = "RadImageButtonElement1"
        '
        'Frmlogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 211)
        Me.Controls.Add(Me.sbtnSettings)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.RadSeparator1)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.txtUser)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(508, 246)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(508, 246)
        Me.Name = "Frmlogin"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(508, 246)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        Me.ThemeName = "TelerikMetroBlue"
        CType(Me.txtUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassword, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblMessage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadSeparator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sbtnSettings, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TelerikMetroBlueTheme1 As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents txtUser As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPassword As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents lblVersion As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents ErrorPro As System.Windows.Forms.ErrorProvider
    Friend WithEvents lblMessage As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadSeparator1 As Telerik.WinControls.UI.RadSeparator
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents sbtnSettings As Telerik.WinControls.UI.RadSplitButton
    Friend WithEvents btnResetPass As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents TelerikMetroBlueTheme2 As Telerik.WinControls.Themes.TelerikMetroBlueTheme
    Friend WithEvents TelerikMetroTheme1 As Telerik.WinControls.Themes.TelerikMetroTheme
    Friend WithEvents Timer2 As Timer
    Friend WithEvents imgCheckServer As Telerik.WinControls.UI.RadImageButtonElement
End Class

