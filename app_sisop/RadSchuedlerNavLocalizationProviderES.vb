Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI

Public Class RadSchuedlerNavLocalizationProviderES

    Inherits SchedulerNavigatorLocalizationProvider

    Public Overrides Function GetLocalizedString(ByVal id As String) As String
        Select Case id
            Case SchedulerNavigatorStringId.DayViewButtonCaption
                Return "Vista por día"
            Case SchedulerNavigatorStringId.WeekViewButtonCaption
                Return "Vista por semana"
            Case SchedulerNavigatorStringId.MonthViewButtonCaption
                Return "Vista por mes"
            Case SchedulerNavigatorStringId.TimelineViewButtonCaption
                Return "Linea de tiempo"
            Case SchedulerNavigatorStringId.ShowWeekendCheckboxCaption
                Return "Mostrar fin de semana"
            Case SchedulerNavigatorStringId.TodayButtonCaptionToday
                Return "Hoy"
            Case SchedulerNavigatorStringId.TodayButtonCaptionThisWeek
                Return "Esta semana"
            Case SchedulerNavigatorStringId.TodayButtonCaptionThisMonth
                Return "Este mes"
        End Select
        Return String.Empty
    End Function

End Class