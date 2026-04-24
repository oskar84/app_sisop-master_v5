Module settings
    ''' <summary>
    ''' Valores que retorna la base de datos al momento de hacer login
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum enumloginUser
        incorrecto = 1
        inactivo = 2
        bloqueado = 3
        primerlogin = 4
        acceso = 5
    End Enum

    ''' <summary>
    ''' Grupo de usuarios que se encuentran en la base de datos
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum enumGruposUser
        administradores = 1
        operador = 2
        proveedor = 3
    End Enum

    ''' <summary>
    ''' Funcion para validar el password
    ''' </summary>
    ''' <param name="pwd">Password</param>
    ''' <param name="minLength">Cantidad de caracteres</param>
    ''' <param name="numUpper">Minimo de Mayusculas</param>
    ''' <param name="numLower">Minimo de Mnusculas</param>
    ''' <param name="numNumbers">Minimo de numeros</param>
    ''' <param name="numSpecial">Caracteres Especiales</param>
    ''' <returns>True/False</returns>
    ''' <remarks></remarks>
    Public Function ValidatePassword(ByVal pwd As String,
    Optional ByVal minLength As Integer = 10,
    Optional ByVal numUpper As Integer = 1,
    Optional ByVal numLower As Integer = 1,
    Optional ByVal numNumbers As Integer = 1,
    Optional ByVal numSpecial As Integer = 1) As Boolean

        ' Replace [A-Z] with \p{Lu}, to allow for Unicode uppercase letters. 
        Dim upper As New System.Text.RegularExpressions.Regex("[A-Z]")
        Dim lower As New System.Text.RegularExpressions.Regex("[a-z]")
        Dim number As New System.Text.RegularExpressions.Regex("[0-9]")

        ' Special is "none of the above". 
        Dim special As New System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]")

        ' Check the length. 
        If Len(pwd) < minLength Then Return False

        ' Check for minimum number of occurrences. 
        If upper.Matches(pwd).Count < numUpper Then Return False
        If lower.Matches(pwd).Count < numLower Then Return False
        If number.Matches(pwd).Count < numNumbers Then Return False
        If special.Matches(pwd).Count < numSpecial Then Return False

        ' Passed all checks. 
        Return True
    End Function
End Module
