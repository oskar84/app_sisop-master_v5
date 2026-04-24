Imports Telerik.WinControls
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI
Imports System.ComponentModel

Public Class frmCalendarInstall
    Private schedulerDataDataSet As New DataSet
    Private _DataAppointments As New DataTable
    Private _DataResources As New DataTable
    Private _AppointmentID As Integer = 0

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ThemeResolutionService.ApplyThemeToControlTree(Me, G_THEME_NAME)

    End Sub

    Private Sub frmCalendarInstall_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = WeekdayName(5)

        'Colocamos que el lenguaje es en español
        RadGridLocalizationProvider.CurrentProvider = New RadGridLocalizationProviderES()
        SchedulerNavigatorLocalizationProvider.CurrentProvider = New RadSchuedlerNavLocalizationProviderES()
        RadSchedulerLocalizationProvider.CurrentProvider = New RadSchuedlerLocalizationProviderES()


        CommandBarStripElement1.OverflowButton.Visibility = ElementVisibility.Collapsed
        rScheduler.HeaderFormat = "dd MMMM"
        rScheduler.AppointmentTitleFormat = "{2} (Inicia: {0} Termina:{1})"
        rScheduler.HeaderFormat = "dddd dd MMMM"
        rScheduler.FocusedDate = Date.Now


        RadSchedulerNavigator1.DateFormat = "dd MMMM"
        RadSchedulerNavigator1.SchedulerNavigatorElement.TimeZonesDropDown.Visibility = ElementVisibility.Collapsed




        loadevents()
    End Sub

    Private Sub RCalendar_SelectionChanged(sender As Object, e As EventArgs) Handles RCalendar.SelectionChanged
        rScheduler.ActiveView.StartDate = RCalendar.SelectedDate
        rScheduler.FocusedDate = RCalendar.SelectedDate
    End Sub

    Private Sub rScheduler_AppointmentAdded(sender As Object, e As AppointmentAddedEventArgs) Handles rScheduler.AppointmentAdded
        Try
            Dim _Values As String = String.Empty
            Dim _Field As String = String.Empty

            _Field = String.Format("Summary, Start, [End], RecurrenceRule, Location, Description, BackgroundId, StatusId, Visible")

            _Values &= String.Format("'{0}', ", e.Appointment.Summary)

            _Values &= String.Format("'{0}', ", e.Appointment.Start.ToString("yyyy/dd/MM HH:mm:ss.mmm"))
            _Values &= String.Format("'{0}', ", e.Appointment.End.ToString("yyyy/dd/MM HH:mm:ss.mmm"))
            _Values &= String.Format("'{0}', ", e.Appointment.RecurrenceRule)
            '_Values &= String.Format("'{0}', ", e.Appointment.MasterEvent)
            _Values &= String.Format("'{0}', ", e.Appointment.Location)
            _Values &= String.Format("'{0}', ", e.Appointment.Description)
            _Values &= String.Format("'{0}', ", e.Appointment.BackgroundId)
            _Values &= String.Format("'{0}', ", e.Appointment.StatusId)
            _Values &= String.Format("'{0}' ", e.Appointment.Visible)

            dbSQL.transaccionInicia()
            dbSQL.fncInsert("Appointments", _Field, _Values, clSQL.opcion.no)
            dbSQL.transaccionTermina()

        Catch ex As Exception
            dbSQL.transaccionCancela()
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Private Sub loadevents(Optional ByVal _Flag As Boolean = True)
        Dim SchedulerBindingDataSource1 As New SchedulerBindingDataSource
        Dim _DataTableAppoinments As New DataTable
        Dim _DataTableResours As New DataTable
        Dim _SQL As String = ""

        If _Flag Then
            _SQL = String.Format(" SELECT * FROM Appointments ")
            _SQL &= String.Format(" WHERE start BETWEEN DATEADD(month, DATEDIFF(month, 0, getdate()), 0) ")
            _SQL &= String.Format(" and DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,GETDATE())+1,0)) ")
            _DataTableAppoinments = dbSQL.fncSelect(_SQL)
        Else
            _SQL = String.Format(" SELECT * FROM Appointments ")
            _SQL &= String.Format(" WHERE start BETWEEN DATEADD(month, DATEDIFF(month, 0, getdate()), 0) ")
            _SQL &= String.Format(" and DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,GETDATE())+1,0)) ")
            _DataTableAppoinments = dbSQL.fncSelect(_SQL)
        End If

        _DataTableResours = dbSQL.fncSelect("SELECT * FROM Resources")

        Dim schedulerBindingDataSource As New SchedulerBindingDataSource

        ' create and assign appointment mapping 
        Dim appointmentMappingInfo As New AppointmentMappingInfo()

        'Dim dataSource As New SchedulerBindingDataSource()
        'dataSource.EventProvider.AppointmentFactory = Me.rScheduler.AppointmentFactory
        'appointmentMappingInfo.Mappings.Add(New SchedulerMapping("Email", "Email"))

        appointmentMappingInfo.UniqueId = "ID"
        appointmentMappingInfo.Start = "Start"
        appointmentMappingInfo.[End] = "End"
        appointmentMappingInfo.Summary = "Summary"
        appointmentMappingInfo.Description = "Description"
        appointmentMappingInfo.Location = "Location"
        appointmentMappingInfo.BackgroundId = "BackgroundID"
        'appointmentMappingInfo.StatusId = "StatusID" 
        appointmentMappingInfo.RecurrenceRule = "RecurrenceRule"
        appointmentMappingInfo.Resources = "FK_AppointmentsResources_Appointments"
        appointmentMappingInfo.ResourceId = "ResourceID"
        schedulerBindingDataSource.EventProvider.Mapping = appointmentMappingInfo
        schedulerBindingDataSource.EventProvider.DataSource = _DataTableAppoinments

        ' create and assign resource mapping 
        Dim resourceMappingInfo As New ResourceMappingInfo()
        resourceMappingInfo.Id = "ID"
        resourceMappingInfo.Name = "ResourceName"
        schedulerBindingDataSource.ResourceProvider.Mapping = resourceMappingInfo
        schedulerBindingDataSource.ResourceProvider.DataSource = _DataTableResours

        ' assign mapped binding data source 
        rScheduler.DataSource = schedulerBindingDataSource
        'Me.rScheduler.GroupType = GroupType.Resource
    End Sub

    Private Sub rScheduler_AppointmentElementDoubleClick(sender As Object, e As EventArgs) Handles rScheduler.AppointmentElementDoubleClick
        Try
            MsgBox(_AppointmentID)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RadSchedulerNavigator1_DayViewClick(sender As Object, e As EventArgs) Handles RadSchedulerNavigator1.DayViewClick
        ' rScheduler.FocusedDate = RCalendar.SelectedDate
        rScheduler.AppointmentTitleFormat = "<b>{2}</b> (Inicia: {0} Termina:{1})"
        rScheduler.ActiveView.StartDate = RCalendar.SelectedDate
    End Sub

    Private Sub RadSchedulerNavigator1_WeekViewClick(sender As Object, e As EventArgs) Handles RadSchedulerNavigator1.WeekViewClick
        rScheduler.AppointmentTitleFormat = "<b>{2}</b> (Inicia: {0} Termina:{1})"
        rScheduler.ActiveView.StartDate = RCalendar.SelectedDate
    End Sub

    Private Sub RadSchedulerNavigator1_MonthViewClick(sender As Object, e As EventArgs) Handles RadSchedulerNavigator1.MonthViewClick
        rScheduler.AppointmentTitleFormat = "{0:HH:mm}-{1:HH:mm} - <b>{2}</b>"
        rScheduler.ActiveView.StartDate = RCalendar.SelectedDate
    End Sub

    Private Sub RCalendar_SelectionChanging(sender As Object, e As SelectionEventArgs) Handles RCalendar.SelectionChanging

    End Sub

    Private Sub RCalendar_PropertyChanged(sender As Object, e As PropertyChangedEventArgs) Handles RCalendar.PropertyChanged
        rScheduler.ActiveView.StartDate = RCalendar.SelectedDate
    End Sub

    'Private Sub rScheduler_ContextMenuShowing(sender As Object, e As SchedulerContextMenuShowingEventArgs) Handles rScheduler.ContextMenuShowing

    'End Sub

    Private Sub EditAppointment(sender As Object, e As EventArgs)
        '        MsgBox(_AppointmentID)
        Dim _EditAppointment As New frmAppointment
        _EditAppointment.ShowDialog(Me)
    End Sub

    Private Sub rScheduler_AppointmentSelected(sender As Object, e As SchedulerAppointmentSelectedEventArgs) Handles rScheduler.AppointmentSelected
        If Not e.Appointment Is Nothing Then
            _AppointmentID = CInt(e.Appointment.UniqueId.ToString)
        End If
    End Sub

    Private Sub rScheduler_ContextMenuOpening(sender As Object, e As SchedulerContextMenuOpeningEventArgs) Handles rScheduler.ContextMenuOpening
        'Dim defaultMenu As New RadDropDownMenu

        'If defaultMenu Is Nothing Then
        '    defaultMenu = e.ContextMenu
        '    Location = defaultMenu.Location
        'End If

        ''If Not TryCast(rScheduler.FocusedElement, AppointmentElement) Is Nothing Then

        ''e.ContextMenu.Items.Clear()
        ''Item para editar un evento
        ''Dim menuEdit As New RadMenuItem("Editar Instalación")
        ''AddHandler menuEdit.Click, AddressOf EditAppointment
        ''e.ContextMenu.Items.Add(menuEdit)

        ''Item para Agregar un evento
        'Dim menuAdd As New RadMenuItem("Cronograma")
        'AddHandler menuAdd.Click, AddressOf EditAppointment
        'e.ContextMenu.Items.Add(menuAdd)
        ''e.ContextMenu = defaultMenu
        ''Else
        ''    e.ContextMenu = defaultMenu
        ''End If
    End Sub
End Class
