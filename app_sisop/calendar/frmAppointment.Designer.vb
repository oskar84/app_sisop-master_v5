<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAppointment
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
        Dim GanttViewTextViewColumn1 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn2 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn3 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn4 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn5 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn6 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn7 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn8 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn9 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn10 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Dim GanttViewTextViewColumn11 As Telerik.WinControls.UI.GanttViewTextViewColumn = New Telerik.WinControls.UI.GanttViewTextViewColumn()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnEdit = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnDelete = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnPrint = New Telerik.WinControls.UI.CommandBarButton()
        Me.rGantt = New Telerik.WinControls.UI.RadGanttView()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rGantt, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.RadCommandBar1.Size = New System.Drawing.Size(877, 30)
        Me.RadCommandBar1.TabIndex = 3
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        Me.CommandBarRowElement1.Text = ""
        Me.CommandBarRowElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnAdd, Me.btnEdit, Me.btnDelete, Me.btnPrint})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'btnAdd
        '
        Me.btnAdd.AccessibleDescription = "CommandBarButton1"
        Me.btnAdd.AccessibleName = "CommandBarButton1"
        Me.btnAdd.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnAdd.DisplayName = "CommandBarButton1"
        Me.btnAdd.Image = Global.Erp.My.Resources.Resources.calendar_add16x16
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Text = ""
        Me.btnAdd.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'btnEdit
        '
        Me.btnEdit.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnEdit.DisplayName = "CommandBarButton2"
        Me.btnEdit.Image = Global.Erp.My.Resources.Resources.calendar_edit16x16
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Text = ""
        Me.btnEdit.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'btnDelete
        '
        Me.btnDelete.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnDelete.DisplayName = "CommandBarButton3"
        Me.btnDelete.Image = Global.Erp.My.Resources.Resources.calendar_delete16x16
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Text = ""
        Me.btnDelete.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'btnPrint
        '
        Me.btnPrint.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnPrint.DisplayName = "CommandBarButton1"
        Me.btnPrint.Image = Global.Erp.My.Resources.Resources.print
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Text = ""
        Me.btnPrint.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'rGantt
        '
        GanttViewTextViewColumn1.DataType = Nothing
        GanttViewTextViewColumn1.FieldName = ""
        GanttViewTextViewColumn1.HeaderText = ""
        GanttViewTextViewColumn1.Name = "appoint_id"
        GanttViewTextViewColumn1.Visible = False
        GanttViewTextViewColumn2.DataType = Nothing
        GanttViewTextViewColumn2.FieldName = ""
        GanttViewTextViewColumn2.HeaderText = "appoint_activity"
        GanttViewTextViewColumn2.Name = "appoint_activity"
        GanttViewTextViewColumn3.DataType = Nothing
        GanttViewTextViewColumn3.FieldName = "appoint_datebegin"
        GanttViewTextViewColumn3.HeaderText = ""
        GanttViewTextViewColumn3.Name = "appoint_datebegin"
        GanttViewTextViewColumn4.DataType = Nothing
        GanttViewTextViewColumn4.FieldName = "appoint_dateend"
        GanttViewTextViewColumn4.HeaderText = ""
        GanttViewTextViewColumn4.Name = "appoint_dateend"
        GanttViewTextViewColumn5.DataType = Nothing
        GanttViewTextViewColumn5.FieldName = "appoint_response"
        GanttViewTextViewColumn5.HeaderText = ""
        GanttViewTextViewColumn5.Name = "appoint_response"
        GanttViewTextViewColumn6.DataType = Nothing
        GanttViewTextViewColumn6.FieldName = ""
        GanttViewTextViewColumn6.HeaderText = "appoint_dependence"
        GanttViewTextViewColumn6.Name = "appoint_dependence"
        GanttViewTextViewColumn7.DataType = Nothing
        GanttViewTextViewColumn7.FieldName = "appoint_development"
        GanttViewTextViewColumn7.HeaderText = ""
        GanttViewTextViewColumn7.Name = "appoint_development"
        GanttViewTextViewColumn8.DataType = Nothing
        GanttViewTextViewColumn8.FieldName = "appoint_phone"
        GanttViewTextViewColumn8.HeaderText = ""
        GanttViewTextViewColumn8.Name = "appoint_phone"
        GanttViewTextViewColumn9.DataType = Nothing
        GanttViewTextViewColumn9.FieldName = "appoint_locate"
        GanttViewTextViewColumn9.HeaderText = ""
        GanttViewTextViewColumn9.Name = "appoint_locate"
        GanttViewTextViewColumn10.DataType = Nothing
        GanttViewTextViewColumn10.FieldName = ""
        GanttViewTextViewColumn10.FormatString = "csys_id"
        GanttViewTextViewColumn10.HeaderText = ""
        GanttViewTextViewColumn10.Name = "csys_id"
        GanttViewTextViewColumn10.Visible = False
        GanttViewTextViewColumn11.DataType = Nothing
        GanttViewTextViewColumn11.FieldName = "appoint_parent"
        GanttViewTextViewColumn11.FormatString = ""
        GanttViewTextViewColumn11.HeaderText = ""
        GanttViewTextViewColumn11.Name = "appoint_parent"
        Me.rGantt.Columns.AddRange(New Telerik.WinControls.UI.GanttViewTextViewColumn() {GanttViewTextViewColumn1, GanttViewTextViewColumn2, GanttViewTextViewColumn3, GanttViewTextViewColumn4, GanttViewTextViewColumn5, GanttViewTextViewColumn6, GanttViewTextViewColumn7, GanttViewTextViewColumn8, GanttViewTextViewColumn9, GanttViewTextViewColumn10, GanttViewTextViewColumn11})
        Me.rGantt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rGantt.EndMember = "appoint_dateend"
        Me.rGantt.Location = New System.Drawing.Point(0, 30)
        Me.rGantt.Name = "rGantt"
        Me.rGantt.ParentMember = "appoint_parent"
        Me.rGantt.Size = New System.Drawing.Size(877, 529)
        Me.rGantt.SplitterWidth = 7
        Me.rGantt.StartMember = "appoint_datebegin"
        Me.rGantt.TabIndex = 4
        Me.rGantt.TaskDataMember = "a"
        Me.rGantt.Text = "RadGanttView1"
        '
        'frmAppointment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(877, 559)
        Me.Controls.Add(Me.rGantt)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Name = "frmAppointment"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Cronograma de instalación"
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rGantt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnEdit As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnDelete As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnPrint As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents rGantt As Telerik.WinControls.UI.RadGanttView
End Class

