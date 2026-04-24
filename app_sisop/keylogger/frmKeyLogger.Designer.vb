<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmkeylogger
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
        Me.txtMonitor = New Telerik.WinControls.UI.RadTextBox()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.Label1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.chkMostrarkeylogger = New Telerik.WinControls.UI.RadCheckBoxElement()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.tmDB = New System.Windows.Forms.Timer(Me.components)
        CType(Me.txtMonitor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtMonitor
        '
        Me.txtMonitor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtMonitor.AutoSize = False
        Me.txtMonitor.Location = New System.Drawing.Point(3, 6)
        Me.txtMonitor.Multiline = True
        Me.txtMonitor.Name = "txtMonitor"
        Me.txtMonitor.Size = New System.Drawing.Size(535, 216)
        Me.txtMonitor.TabIndex = 0
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.Label1, Me.chkMostrarkeylogger})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 227)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(541, 24)
        Me.RadStatusStrip1.TabIndex = 1
        Me.RadStatusStrip1.Text = "RadStatusStrip1"
        '
        'Label1
        '
        Me.Label1.AccessibleDescription = "No Activo"
        Me.Label1.AccessibleName = "No Activo"
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Name = "Label1"
        Me.RadStatusStrip1.SetSpring(Me.Label1, False)
        Me.Label1.Text = "No Activo"
        Me.Label1.TextWrap = True
        Me.Label1.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'chkMostrarkeylogger
        '
        Me.chkMostrarkeylogger.AccessibleDescription = "Mostrar"
        Me.chkMostrarkeylogger.AccessibleName = "Mostrar"
        Me.chkMostrarkeylogger.Checked = False
        Me.chkMostrarkeylogger.Name = "chkMostrarkeylogger"
        Me.chkMostrarkeylogger.ReadOnly = False
        Me.RadStatusStrip1.SetSpring(Me.chkMostrarkeylogger, False)
        Me.chkMostrarkeylogger.Text = "Mostrar"
        Me.chkMostrarkeylogger.Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 10000
        '
        'tmDB
        '
        Me.tmDB.Enabled = True
        Me.tmDB.Interval = 23000
        '
        'frmkeylogger
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(541, 251)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.txtMonitor)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmkeylogger"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "KeyLogger"
        CType(Me.txtMonitor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtMonitor As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents Label1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents tmDB As System.Windows.Forms.Timer
    Friend WithEvents chkMostrarkeylogger As Telerik.WinControls.UI.RadCheckBoxElement
End Class

