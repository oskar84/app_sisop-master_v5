Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinControls.UI

Public Class RadGridLocalizationProviderES
    Inherits RadGridLocalizationProvider

    Public Overloads Overrides Function GetLocalizedString(ByVal id As String) As String
        Select Case id
            Case RadGridStringId.AddNewRowString
                Return "Clic aquí para agregar una fila"
            Case RadGridStringId.BestFitMenuItem
                Return "Ajustar al contenido"
            Case RadGridStringId.ClearSortingMenuItem
                Return "Re-ordenar"
            Case RadGridStringId.ClearValueMenuItem
                Return "Limpiar celda"
            Case RadGridStringId.ColumnChooserFormCaption
                Return "Selector de columnas"
            Case RadGridStringId.ColumnChooserFormMessage
                Return "Para ocultar una columna," & Chr(13) & "" & Chr(10) & " arrastre hacia esta ventana."
            Case RadGridStringId.ColumnChooserMenuItem
                Return "Selector de columnas"
            Case RadGridStringId.ConditionalFormattingBtnAdd
                Return "Agregar"
            Case RadGridStringId.ConditionalFormattingBtnApply
                Return "Aplicar"
            Case RadGridStringId.ConditionalFormattingBtnCancel
                Return "Cancelar"
            Case RadGridStringId.ConditionalFormattingBtnOK
                Return "Aceptar"
            Case RadGridStringId.ConditionalFormattingBtnRemove
                Return "Quitar"
            Case RadGridStringId.ConditionalFormattingCaption
                Return "Configurar formato condicional"
            Case RadGridStringId.ConditionalFormattingChkApplyToRow
                Return "Aplicar a toda la fila"
            Case RadGridStringId.ConditionalFormattingChooseOne
                Return "Seleccione una opción"
            Case RadGridStringId.ConditionalFormattingContains
                Return "Contiene"
            Case RadGridStringId.ConditionalFormattingDoesNotContain
                Return "No contiene"
            Case RadGridStringId.ConditionalFormattingEndsWith
                Return "Termina"
            Case RadGridStringId.ConditionalFormattingEqualsTo
                Return "Igual"
            Case RadGridStringId.ConditionalFormattingGrpConditions
                Return "Condiciones"
            Case RadGridStringId.ConditionalFormattingGrpProperties
                Return "Propiedades"
            Case RadGridStringId.ConditionalFormattingIsBetween
                Return "Entre"
            Case RadGridStringId.ConditionalFormattingIsGreaterThan
                Return "Mayor"
            Case RadGridStringId.ConditionalFormattingIsGreaterThanOrEqual
                Return "Mayor igual"
            Case RadGridStringId.ConditionalFormattingIsLessThan
                Return "Menor"
            Case RadGridStringId.ConditionalFormattingIsLessThanOrEqual
                Return "Menor igual"
            Case RadGridStringId.ConditionalFormattingIsNotBetween
                Return "No entre"
            Case RadGridStringId.ConditionalFormattingIsNotEqualTo
                Return "No igual"
            Case RadGridStringId.ConditionalFormattingLblColumn
                Return "Columna:"
            Case RadGridStringId.ConditionalFormattingLblName
                Return "Nombre:"
            Case RadGridStringId.ConditionalFormattingLblType
                Return "Tipo:"
            Case RadGridStringId.ConditionalFormattingLblValue1
                Return "Valor 1:"
            Case RadGridStringId.ConditionalFormattingLblValue2
                Return "Valor 2:"
            Case RadGridStringId.ConditionalFormattingMenuItem
                Return "Formato condicional"
            Case RadGridStringId.ConditionalFormattingRuleAppliesOn
                Return "Aplicar regla para"
            Case RadGridStringId.ConditionalFormattingStartsWith
                Return "Inicia"
            Case RadGridStringId.CopyMenuItem
                Return "Copiar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogBtnCancel
                Return "Cancelar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogBtnOk
                Return "Aceptar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogCaption
                Return "Personalizar filtro"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogCheckBoxNot
                Return "No"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogLabel
                Return "Criterios de filtrado"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogRbAnd
                Return "Y"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterDialogRbOr
                Return "O"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.CustomFilterMenuItem
                Return "Personalizar filtro"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.DeleteRowMenuItem
                Return "Eliminar fila"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.EditMenuItem
                Return "Editar celda"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionBetween
                Return "Entre"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionContains
                Return "Contiene"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionCustom
                Return "Personalizar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionDoesNotContain
                Return "No contiene"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionEndsWith
                Return "Termina"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionEqualTo
                Return "Igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionGreaterThan
                Return "Mayor"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionGreaterThanOrEqualTo
                Return "Mayor igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionIsEmpty
                Return "Vacios"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionIsNull
                Return "Nulos"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionLessThan
                Return "Menor"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionLessThanOrEqualTo
                Return "Menor igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionNoFilter
                Return "Sin filtrar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionNotBetween
                Return "No entre"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionNotEqualTo
                Return "No igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionNotIsEmpty
                Return "No vacio"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionNotIsNull
                Return "No nulo"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterFunctionStartsWith
                Return "Inicia"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorBetween
                Return "Entre"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorContains
                Return "Contiene"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorCustom
                Return "Personalizado"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorDoesNotContain
                Return "No contiene"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorEndsWith
                Return "Termina"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorEqualTo
                Return "Igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorGreaterThan
                Return "Mayor"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorGreaterThanOrEqualTo
                Return "Mayor igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorIsContainedIn
                Return "Contiene en"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorIsEmpty
                Return "Vacio"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorIsLike
                Return "Es como"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorIsNull
                Return "Nulo"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorLessThan
                Return "Menor"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorLessThanOrEqualTo
                Return "Menor igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNoFilter
                Return "Sin filtrar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotBetween
                Return "No entre"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotEqualTo
                Return "No igual"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotIsContainedIn
                Return "No contiene en"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotIsEmpty
                Return "No vacio"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotIsLike
                Return "No como"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorNotIsNull
                Return "No nulo"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.FilterOperatorStartsWith
                Return "Inicia"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.GroupByThisColumnMenuItem
                Return "Agrupar columna"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.GroupingPanelDefaultMessage
                Return "Arrastrar aquí el encabezado de columna para agrupar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.GroupingPanelHeader
                Return "Columnas agrupadas"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.HideMenuItem
                Return "Ocular columna"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.NoDataText
                Return "No hay datos para mostrar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.PasteMenuItem
                Return "Pegar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.PinAtLeftMenuItem
                Return "Aplilar a la izquierda"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.PinAtRightMenuItem
                Return "Apilar a la derecha"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.PinMenuItem
                Return "Apilar"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.SortAscendingMenuItem
                Return "Ordenar Ascendente"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.SortDescendingMenuItem
                Return "Ordenar Descendente"
            Case Telerik.WinControls.UI.Localization.RadGridStringId.UngroupThisColumn
                Return "Desagrupar columna"""
            Case Telerik.WinControls.UI.Localization.RadGridStringId.UnpinMenuItem
                Return "Desapilar"
         
            Case Else
                Return MyBase.GetLocalizedString(id)
        End Select
    End Function

End Class