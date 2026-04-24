<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProxy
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
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.txtProxy = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPuerto = New Telerik.WinControls.UI.RadTextBox()
        Me.txtUsuario = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPass = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProxy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPuerto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(22, 115)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 4
        Me.btnOk.Text = "Ok"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'txtProxy
        '
        Me.txtProxy.Location = New System.Drawing.Point(69, 14)
        Me.txtProxy.MaxLength = 50
        Me.txtProxy.Name = "txtProxy"
        Me.txtProxy.Size = New System.Drawing.Size(131, 20)
        Me.txtProxy.TabIndex = 0
        Me.txtProxy.Text = "10.2.0.77"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(32, 15)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(34, 18)
        Me.RadLabel1.TabIndex = 9
        Me.RadLabel1.Text = "Proxy"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(27, 39)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(39, 18)
        Me.RadLabel2.TabIndex = 10
        Me.RadLabel2.Text = "Puerto"
        '
        'txtPuerto
        '
        Me.txtPuerto.Location = New System.Drawing.Point(69, 38)
        Me.txtPuerto.MaxLength = 50
        Me.txtPuerto.Name = "txtPuerto"
        Me.txtPuerto.Size = New System.Drawing.Size(131, 20)
        Me.txtPuerto.TabIndex = 1
        Me.txtPuerto.Text = "80"
        '
        'txtUsuario
        '
        Me.txtUsuario.Location = New System.Drawing.Point(69, 62)
        Me.txtUsuario.MaxLength = 50
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(131, 20)
        Me.txtUsuario.TabIndex = 2
        Me.txtUsuario.Text = "bi-central\"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(22, 61)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(44, 18)
        Me.RadLabel3.TabIndex = 13
        Me.RadLabel3.Text = "Usuario"
        '
        'txtPass
        '
        Me.txtPass.Location = New System.Drawing.Point(69, 86)
        Me.txtPass.MaxLength = 50
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(131, 20)
        Me.txtPass.TabIndex = 3
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(13, 85)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(53, 18)
        Me.RadLabel4.TabIndex = 15
        Me.RadLabel4.Text = "Password"
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(121, 115)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'FrmProxy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(212, 152)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.txtPuerto)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.txtProxy)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.RadLabel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "FrmProxy"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Proxy Settings"
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProxy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPuerto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtProxy As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPuerto As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtUsuario As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPass As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
End Class

