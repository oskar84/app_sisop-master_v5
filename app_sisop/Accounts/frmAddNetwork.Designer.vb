<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddNetwork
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAddNetwork))
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.ErrorPro = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.btnActivo = New Telerik.WinControls.UI.RadToggleButton()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.txtNAT = New Telerik.WinControls.UI.RadTextBox()
        Me.txtIP = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnActivo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNAT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(60, 15)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(18, 18)
        Me.RadLabel1.TabIndex = 0
        Me.RadLabel1.Text = "IP:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(48, 41)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(30, 18)
        Me.RadLabel2.TabIndex = 1
        Me.RadLabel2.Text = "NAT:"
        '
        'ErrorPro
        '
        Me.ErrorPro.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.ErrorPro.ContainerControl = Me
        Me.ErrorPro.Icon = CType(resources.GetObject("ErrorPro.Icon"), System.Drawing.Icon)
        '
        'btnActivo
        '
        Me.btnActivo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.btnActivo.Image = Global.Erp.My.Resources.Resources.employee_man16x16
        Me.btnActivo.Location = New System.Drawing.Point(83, 66)
        Me.btnActivo.Name = "btnActivo"
        Me.btnActivo.Size = New System.Drawing.Size(72, 24)
        Me.btnActivo.TabIndex = 2
        Me.btnActivo.Text = "Activo"
        Me.btnActivo.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnActivo.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'btnCancel
        '
        Me.btnCancel.Image = Global.Erp.My.Resources.Resources.delete_button_error
        Me.btnCancel.Location = New System.Drawing.Point(130, 99)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(79, 25)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "Cancelar"
        Me.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.ThemeName = "TelerikMetroBlue"
        '
        'btnOk
        '
        Me.btnOk.Image = Global.Erp.My.Resources.Resources.ok_button
        Me.btnOk.Location = New System.Drawing.Point(19, 99)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(79, 25)
        Me.btnOk.TabIndex = 3
        Me.btnOk.Text = "Grabar"
        Me.btnOk.ThemeName = "TelerikMetroBlue"
        '
        'txtNAT
        '
        Me.txtNAT.Location = New System.Drawing.Point(83, 40)
        Me.txtNAT.MaxLength = 15
        Me.txtNAT.Name = "txtNAT"
        Me.txtNAT.NullText = "NAT"
        Me.txtNAT.Size = New System.Drawing.Size(100, 20)
        Me.txtNAT.TabIndex = 1
        '
        'txtIP
        '
        Me.txtIP.Location = New System.Drawing.Point(83, 14)
        Me.txtIP.MaxLength = 15
        Me.txtIP.Name = "txtIP"
        Me.txtIP.NullText = "IP"
        Me.txtIP.Size = New System.Drawing.Size(100, 20)
        Me.txtIP.TabIndex = 0
        '
        'FrmAddNetwork
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(228, 133)
        Me.Controls.Add(Me.txtIP)
        Me.Controls.Add(Me.txtNAT)
        Me.Controls.Add(Me.btnActivo)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(236, 163)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(236, 163)
        Me.Name = "FrmAddNetwork"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(236, 163)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Agregar Direccion"
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorPro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnActivo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNAT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents ErrorPro As System.Windows.Forms.ErrorProvider
    Friend WithEvents btnActivo As Telerik.WinControls.UI.RadToggleButton
    Friend WithEvents txtIP As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtNAT As Telerik.WinControls.UI.RadTextBox
End Class

