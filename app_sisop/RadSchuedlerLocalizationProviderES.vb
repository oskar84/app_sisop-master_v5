Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI

Public Class RadSchuedlerLocalizationProviderES
    Inherits RadSchedulerLocalizationProvider

    Public Overrides Function GetLocalizedString(ByVal id As String) As String
        Select Case id
            Case RadSchedulerStringId.NextAppointment
                Return "Proximo Evento"
            Case RadSchedulerStringId.PreviousAppointment
                Return "Evento anterior"
            Case RadSchedulerStringId.AppointmentDialogTitle
                Return "Editar evento"
            Case RadSchedulerStringId.AppointmentDialogSubject
                Return "Titulo:"
            Case RadSchedulerStringId.AppointmentDialogLocation
                Return "Lugar:"
            Case RadSchedulerStringId.AppointmentDialogBackground
                Return "Color:"
            Case RadSchedulerStringId.AppointmentDialogDescription
                Return "Descripción:"
            Case RadSchedulerStringId.AppointmentDialogStartTime
                Return "Inicia:"
            Case RadSchedulerStringId.AppointmentDialogEndTime
                Return "Termina:"
            Case RadSchedulerStringId.AppointmentDialogAllDay
                Return "Todo el dia"
            Case RadSchedulerStringId.AppointmentDialogResource
                Return "Ambiente:"
            Case RadSchedulerStringId.AppointmentDialogStatus
                Return "Show time as:"
            Case RadSchedulerStringId.AppointmentDialogOK
                Return "OK"
            Case RadSchedulerStringId.AppointmentDialogCancel
                Return "Cancelar"
            Case RadSchedulerStringId.AppointmentDialogDelete
                Return "Eliminar"
            Case RadSchedulerStringId.AppointmentDialogRecurrence
                Return "Recurrente"
            Case RadSchedulerStringId.OpenRecurringDialogTitle
                Return "Open Recurring Item"
            Case RadSchedulerStringId.DeleteRecurrenceDialogOK
                Return "OK"
            Case RadSchedulerStringId.OpenRecurringDialogOK
                Return "OK"
            Case RadSchedulerStringId.DeleteRecurrenceDialogCancel
                Return "Cancelar"
            Case RadSchedulerStringId.OpenRecurringDialogCancel
                Return "Cancelar"
            Case RadSchedulerStringId.OpenRecurringDialogLabel
                Return """{0}"" is a recurring" & vbLf & "appointment. Do you want to open" & vbLf & "only this occurrence or the series?"
            Case RadSchedulerStringId.OpenRecurringDialogRadioOccurrence
                Return "Open this occurrence."
            Case RadSchedulerStringId.OpenRecurringDialogRadioSeries
                Return "Abrir la serie."
            Case RadSchedulerStringId.DeleteRecurrenceDialogTitle
                Return "Confirmar Eliminacion"
            Case RadSchedulerStringId.DeleteRecurrenceDialogRadioOccurrence
                Return "Delete this occurrence."
            Case RadSchedulerStringId.DeleteRecurrenceDialogRadioSeries
                Return "Eliminar esta serie."
            Case RadSchedulerStringId.DeleteRecurrenceDialogLabel
                Return "Do you want to delete all occurrences of the recurring appointment ""{0}"", or just this one?"
                'Case RadSchedulerStringId.RecurrenceDragDropCreateExceptionDialogText
                '    Return "You changed the date of a single occurrence of a recurring appointment. To change all the dates, open the series." & vbLf & "Do you want to change just this one?"
                'Case RadSchedulerStringId.RecurrenceDragDropValidationSameDateText
                '    Return "Two occurrences of the same series cannot occur on the same day."
                'Case RadSchedulerStringId.RecurrenceDragDropValidationSkipOccurrenceText
                '    Return "Cannot reschedule an occurrence of a recurring appointment if it skips over a later occurrence of the same appointment."
            Case RadSchedulerStringId.RecurrenceDialogMessageBoxText
                Return "Start date should be before EndBy date."
            Case RadSchedulerStringId.RecurrenceDialogMessageBoxWrongRecurrenceRuleText
                Return "The recurrence pattern is not valid."
            Case RadSchedulerStringId.RecurrenceDialogMessageBoxTitle
                Return "Validation error"
            Case RadSchedulerStringId.RecurrenceDialogTitle
                Return "Edit Recurrence"
            Case RadSchedulerStringId.RecurrenceDialogAppointmentTimeGroup
                Return "Appointment time"
            Case RadSchedulerStringId.RecurrenceDialogDuration
                Return "Duracion:"
            Case RadSchedulerStringId.RecurrenceDialogAppointmentEnd
                Return "Termina:"
            Case RadSchedulerStringId.RecurrenceDialogAppointmentStart
                Return "Inicia:"
            Case RadSchedulerStringId.RecurrenceDialogRecurrenceGroup
                Return "Recurrence pattern"
            Case RadSchedulerStringId.RecurrenceDialogRangeGroup
                Return "Range of recurrence"
            Case RadSchedulerStringId.RecurrenceDialogOccurrences
                Return "occurrences"
            Case RadSchedulerStringId.RecurrenceDialogRecurrenceStart
                Return "Inicia:"
            Case RadSchedulerStringId.RecurrenceDialogYearly
                Return "Anual"
                'Case RadSchedulerStringId.RecurrenceDialogHourly
                '    Return "Hourly"
            Case RadSchedulerStringId.RecurrenceDialogMonthly
                Return "Mensual"
            Case RadSchedulerStringId.RecurrenceDialogWeekly
                Return "Semanal"
            Case RadSchedulerStringId.RecurrenceDialogDaily
                Return "Diaria"
            Case RadSchedulerStringId.RecurrenceDialogEndBy
                Return "End by:"
            Case RadSchedulerStringId.RecurrenceDialogEndAfter
                Return "End after:"
            Case RadSchedulerStringId.RecurrenceDialogNoEndDate
                Return "No end date"
                'Case RadSchedulerStringId.RecurrenceDialogAllDay
                '    Return "All day event"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown1Day
                '    Return "1 day"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown2Days
                '    Return "2 days"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown3Days
                '    Return "3 days"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown4Days
                '    Return "4 days"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown1Week
                '    Return "1 week"
                'Case RadSchedulerStringId.RecurrenceDialogDurationDropDown2Weeks
                '    Return "2 weeks"
            Case RadSchedulerStringId.RecurrenceDialogOK
                Return "OK"
            Case RadSchedulerStringId.RecurrenceDialogCancel
                Return "Cancel"
            Case RadSchedulerStringId.RecurrenceDialogRemoveRecurrence
                Return "Remove Recurrence"
                'Case RadSchedulerStringId.HourlyRecurrenceEvery
                '    Return "Every"
                'Case RadSchedulerStringId.HourlyRecurrenceHours
                '    Return "hour(s)"
            Case RadSchedulerStringId.DailyRecurrenceEveryDay
                Return "Every"
            Case RadSchedulerStringId.DailyRecurrenceEveryWeekday
                Return "Every weekday"
            Case RadSchedulerStringId.DailyRecurrenceDays
                Return "día(s)"
            Case RadSchedulerStringId.WeeklyRecurrenceRecurEvery
                Return "Recur every"
            Case RadSchedulerStringId.WeeklyRecurrenceWeeksOn
                Return "semana(s):"
            Case RadSchedulerStringId.WeeklyRecurrenceSunday
                Return "Domingo"
            Case RadSchedulerStringId.WeeklyRecurrenceMonday
                Return "Lunes"
            Case RadSchedulerStringId.WeeklyRecurrenceTuesday
                Return "Martes"
            Case RadSchedulerStringId.WeeklyRecurrenceWednesday
                Return "Miercoles"
            Case RadSchedulerStringId.WeeklyRecurrenceThursday
                Return "Jueves"
            Case RadSchedulerStringId.WeeklyRecurrenceFriday
                Return "Viernes"
            Case RadSchedulerStringId.WeeklyRecurrenceSaturday
                Return "Sabado"
            Case RadSchedulerStringId.WeeklyRecurrenceDay
                Return "Dia"
            Case RadSchedulerStringId.WeeklyRecurrenceWeekday
                Return "Weekday"
            Case RadSchedulerStringId.WeeklyRecurrenceWeekendDay
                Return "Weekend day"
            Case RadSchedulerStringId.MonthlyRecurrenceDay
                Return "Day"
            Case RadSchedulerStringId.MonthlyRecurrenceWeek
                Return "The"
            Case RadSchedulerStringId.MonthlyRecurrenceDayOfMonth
                Return "of every"
            Case RadSchedulerStringId.MonthlyRecurrenceMonths
                Return "month(s)"
            Case RadSchedulerStringId.MonthlyRecurrenceWeekOfMonth
                Return "of every"
            Case RadSchedulerStringId.MonthlyRecurrenceFirst
                Return "First"
            Case RadSchedulerStringId.MonthlyRecurrenceSecond
                Return "Second"
            Case RadSchedulerStringId.MonthlyRecurrenceThird
                Return "Third"
            Case RadSchedulerStringId.MonthlyRecurrenceFourth
                Return "Fourth"
            Case RadSchedulerStringId.MonthlyRecurrenceLast
                Return "Last"
            Case RadSchedulerStringId.YearlyRecurrenceDayOfMonth
                Return "Every"
            Case RadSchedulerStringId.YearlyRecurrenceWeekOfMonth
                Return "The"
            Case RadSchedulerStringId.YearlyRecurrenceOfMonth
                Return "of"
            Case RadSchedulerStringId.YearlyRecurrenceJanuary
                Return "Enero"
            Case RadSchedulerStringId.YearlyRecurrenceFebruary
                Return "Febrero"
            Case RadSchedulerStringId.YearlyRecurrenceMarch
                Return "Marzo"
            Case RadSchedulerStringId.YearlyRecurrenceApril
                Return "Abril"
            Case RadSchedulerStringId.YearlyRecurrenceMay
                Return "Mayo"
            Case RadSchedulerStringId.YearlyRecurrenceJune
                Return "Junio"
            Case RadSchedulerStringId.YearlyRecurrenceJuly
                Return "Julio"
            Case RadSchedulerStringId.YearlyRecurrenceAugust
                Return "Augosto"
            Case RadSchedulerStringId.YearlyRecurrenceSeptember
                Return "Septiembre"
            Case RadSchedulerStringId.YearlyRecurrenceOctober
                Return "octubre"
            Case RadSchedulerStringId.YearlyRecurrenceNovember
                Return "Noviembre"
            Case RadSchedulerStringId.YearlyRecurrenceDecember
                Return "Deciembre"
            Case RadSchedulerStringId.BackgroundNone
                Return "Ninguno"
            Case RadSchedulerStringId.BackgroundImportant
                Return "Importante"
            Case RadSchedulerStringId.BackgroundBusiness
                Return "Negocios"
            Case RadSchedulerStringId.BackgroundPersonal
                Return "Personal"
            Case RadSchedulerStringId.BackgroundVacation
                Return "Vacaciones"
            Case RadSchedulerStringId.BackgroundMustAttend
                Return "Deben asistir"
            Case RadSchedulerStringId.BackgroundTravelRequired
                Return "Requiere viaje"
            Case RadSchedulerStringId.BackgroundNeedsPreparation
                Return "Necesita preparación"
            Case RadSchedulerStringId.BackgroundBirthday
                Return "Cumpleaños"
            Case RadSchedulerStringId.BackgroundAnniversary
                Return "Aniversario"
            Case RadSchedulerStringId.BackgroundPhoneCall
                Return "Llamada telefonica"
            Case RadSchedulerStringId.StatusBusy
                Return "Ocupado"
            Case RadSchedulerStringId.StatusFree
                Return "Libre"
            Case RadSchedulerStringId.StatusTentative
                Return "Tentativo"
            Case RadSchedulerStringId.StatusUnavailable
                Return "No disponible"
            Case RadSchedulerStringId.ReminderNone
                Return "Ninguno"
            Case RadSchedulerStringId.ReminderZeroMinutes
                Return "0 Minutos"
            Case RadSchedulerStringId.ReminderFiveMinutes
                Return "5 Minutos"
            Case RadSchedulerStringId.ReminderTenMinutes
                Return "10 Minutos"
            Case RadSchedulerStringId.ReminderFifteenMinutes
                Return "15 Minutos"
            Case RadSchedulerStringId.ReminderThirtyMinutes
                Return "30 Minutos"
            Case RadSchedulerStringId.ReminderOneHour
                Return "1 Hora"
            Case RadSchedulerStringId.ReminderTwoHours
                Return "2 Horas"
            Case RadSchedulerStringId.ReminderThreeHours
                Return "3 Horas"
            Case RadSchedulerStringId.ReminderFourHours
                Return "4 Horas"
            Case RadSchedulerStringId.ReminderFiveHours
                Return "5 Horas"
            Case RadSchedulerStringId.ReminderSixHours
                Return "6 Horas"
            Case RadSchedulerStringId.ReminderSevenHours
                Return "7 Horas"
            Case RadSchedulerStringId.ReminderEightHours
                Return "8 Horas"
            Case RadSchedulerStringId.ReminderNineHours
                Return "9 Horas"
            Case RadSchedulerStringId.ReminderTenHours
                Return "10 Horas"
            Case RadSchedulerStringId.ReminderElevenHours
                Return "11 Horas"
            Case RadSchedulerStringId.ReminderTwelveHours
                Return "12 Horas"
            Case RadSchedulerStringId.ReminderEighteenHours
                Return "18 Horas"
            Case RadSchedulerStringId.ReminderOneDay
                Return "1 día"
            Case RadSchedulerStringId.ReminderTwoDays
                Return "2 día"
            Case RadSchedulerStringId.ReminderThreeDays
                Return "3 día"
            Case RadSchedulerStringId.ReminderFourDays
                Return "4 día"
            Case RadSchedulerStringId.ReminderOneWeek
                Return "1 Semana"
            Case RadSchedulerStringId.ReminderTwoWeeks
                Return "2 Semanas"
            Case RadSchedulerStringId.Reminder
                Return "Recordar"
            Case RadSchedulerStringId.ContextMenuNewAppointment
                Return "Nueva Instalación"
            Case RadSchedulerStringId.ContextMenuEditAppointment
                Return "Editar Instalación"
            Case RadSchedulerStringId.ContextMenuNewRecurringAppointment
                Return "Nuevo evento recursivo"
            Case RadSchedulerStringId.ContextMenu60Minutes
                Return "60 Minutos"
            Case RadSchedulerStringId.ContextMenu30Minutes
                Return "30 Minutos"
            Case RadSchedulerStringId.ContextMenu15Minutes
                Return "15 Minutos"
            Case RadSchedulerStringId.ContextMenu10Minutes
                Return "10 Minutos"
            Case RadSchedulerStringId.ContextMenu6Minutes
                Return "6 Minutos"
            Case RadSchedulerStringId.ContextMenu5Minutes
                Return "5 Minutos"
            Case RadSchedulerStringId.ContextMenuNavigateToNextView
                Return "Siguiente vista"
            Case RadSchedulerStringId.ContextMenuNavigateToPreviousView
                Return "vista anterior"
            Case RadSchedulerStringId.ContextMenuTimescales
                Return "Escala de tiempo"
            Case RadSchedulerStringId.ContextMenuTimescalesYear
                Return "Año"
            Case RadSchedulerStringId.ContextMenuTimescalesMonth
                Return "Mes"
            Case RadSchedulerStringId.ContextMenuTimescalesWeek
                Return "Semana"
            Case RadSchedulerStringId.ContextMenuTimescalesDay
                Return "Día"
            Case RadSchedulerStringId.ContextMenuTimescalesHour
                Return "Hora"
            Case RadSchedulerStringId.ContextMenuTimescalesHalfHour
                Return "30 minutos"
            Case RadSchedulerStringId.ContextMenuTimescalesFifteenMinutes
                Return "15 minutos"
            Case RadSchedulerStringId.ErrorProviderWrongAppointmentDates
                Return "Appointment end time is less or equal to start time!"
            Case RadSchedulerStringId.ErrorProviderWrongExceptionDuration
                Return "Recurrence interval must be greater or equal to appointment duration!"
                'Case RadSchedulerStringId.ErrorProviderExceptionSameDate
                '    Return "Two occurrences of the same series cannot occur on the same day."
                'Case RadSchedulerStringId.ErrorProviderExceptionSkipOverDate
                '    Return "Recurrence exception cannot skip over a later occurrence of the same appointment."
            Case RadSchedulerStringId.TimeZoneLocal
                Return "Local"
            Case Else
                Return id
        End Select
        Return String.Empty
    End Function
End Class
