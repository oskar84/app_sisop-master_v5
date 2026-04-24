Imports System.Configuration
Imports System.Globalization
Imports Telerik.WinControls

Module variables
''' <summary>
    ''' Declaración de la API para liberar Memoria
    ''' </summary>
    ''' <param name="procHandle"></param>
    ''' <param name="min"></param>
    ''' <param name="max"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    ''' <summary>
    '''Tema General de la Aplicacion 
    ''' </summary>
    ''' <remarks></remarks>
    Public G_THEME_NAME As String = "TelerikMetro"
    'Public G_THEME_NAME As String = "TelerikMetroTouch"
    'Public G_THEME_NAME As String = "Office2007Black"
    ''' <summary>
    ''' Clase para encriptar y desencriptar
    ''' </summary>
    ''' <remarks></remarks>
    Public dbEncrypt As New Erp.objEncrypt("ag4rh+t3r1twe32r1asdf4dsf321wer+65sdf321er")
    ''' <summary>
    ''' Usuario Logueado
    ''' </summary>
    ''' <remarks></remarks>
    Public G_USER_LOGIN As String = String.Empty
    ''' <summary>
    ''' Nombre de Usuario
    ''' </summary>
    ''' <remarks></remarks>
    Public G_USER_NAME As String = String.Empty
    ''' <summary>
    ''' ID del Usuario
    ''' </summary>
    ''' <remarks></remarks>
    Public G_USER_ID As Integer = 0
    ''' <summary>
    '''  Grupo al que pertenece el usuario
    ''' </summary>
    ''' <remarks></remarks>
    Public G_USER_GROUP As Integer = 0
    ''' <summary>
    ''' WorkGroup al que pertenece el usuario
    ''' </summary>
    ''' <remarks></remarks>
    Public G_USER_WORKGROUP As String = String.Empty
    ''' <summary>
    ''' Variable que contiene el id de las session del proveedor
    ''' </summary>
    ''' <remarks></remarks>
    Public G_SESSION_ID As Integer = 0

    ''' <summary>
    ''' Variable para identificar si estas en LOCALDB
    ''' </summary>
    Public G_LOCALDB As Boolean = False

    ''' <summary>
    ''' Metodo para controlar el tiempo de cierre luego de inactividad
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_TIME_RESTART_APP As Integer
        Get
            Return ConfigurationManager.AppSettings.Get("_TimeClose")
        End Get
        Set(value As Integer)
            ExecGrabaConfiguracion("_TimeClose", value)
        End Set
    End Property

    Public Property G_TIME_ACTIVE As Boolean
        Get
            Return ConfigurationManager.AppSettings.Get("_TimeActive")
        End Get
        Set(value As Boolean)
            ExecGrabaConfiguracion("_TimeActive", value)
        End Set
    End Property

    ''' <summary>
    ''' Propierdad que controla la variable si es reinicio o no
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FLAG_RESTART As Integer
        Get
            Return ConfigurationManager.AppSettings.Get("_restart")
        End Get
        Set(value As Integer)
            ExecGrabaConfiguracion("_restart", value)
        End Set
    End Property

    ''' <summary>
    ''' Propiedad que controla el Archivo XML donde se guardaran los servidores en el RDP
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FILE_RDP_XML As String
        Get
            Return ConfigurationManager.AppSettings.Get("_FileRdp")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_FileRdp", value)
        End Set
    End Property

    ''' <summary>
    ''' Propiedad que controla el Archivo XML donde se guardaran los servidores en el RDP Temporales
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FILE_RDP_TEMP_XML As String
        Get
            Return ConfigurationManager.AppSettings.Get("_FileRdpTmp")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_FileRdpTmp", value)
        End Set
    End Property

    ''' <summary>
    ''' Propiedad que controla el Nombre de Archivo XML donde se guardaran los servidores en el RDP Temporales
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FILE_RDP_NAME_XML As String
        Get
            Return ConfigurationManager.AppSettings.Get("_FileRdpName")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_FileRdpName", value)
        End Set
    End Property

    ''' <summary>
    ''' Propiedad que controla la extension de Archivo "XML" donde se guardaran los servidores en el RDP Temporales
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FILE_RDP_TYPE_XML As String
        Get
            Return ConfigurationManager.AppSettings.Get("_FileRdpType")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_FileRdpType", value)
        End Set
    End Property





    ''' <summary>
    ''' Propiedad que cuenta con el nombre del formulario que se iniciara despues el login
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FORM_START As String
        Get
            Return ConfigurationManager.AppSettings.Get("_Form")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_Form", value)
        End Set
    End Property

    ''' <summary>
    ''' Configuracion del archivo de KeyLogger
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property G_FILE_KEYLOGGER As String
        Get
            Return ConfigurationManager.AppSettings.Get("_FileKl")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_FileKl", value)
        End Set
    End Property

    ''' <summary>
    ''' Variable que indica si esta activa la sincronizacion de la base de datos
    ''' </summary>
    ''' <returns></returns>
    Public Property G_SYNCDB As String
        Get
            Return ConfigurationManager.AppSettings.Get("_SyncDB")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_SyncDB", value)
        End Set
    End Property

    ''' <summary>
    ''' Variable que indica la hora de sincronizacion
    ''' </summary>
    ''' <returns></returns>
    Public Property G_SYNCDBTIME As String
        Get
            Return ConfigurationManager.AppSettings.Get("_SyncDBTime")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_SyncDBTime", value)
        End Set
    End Property

    ''' <summary>
    ''' Variable que indica los dias donde se actualizara la base de datos
    ''' </summary>
    ''' <returns></returns>
    Public Property G_SYNCDBDATE As String
        Get
            Return ConfigurationManager.AppSettings.Get("_SyncDBDates")
        End Get
        Set(value As String)
            ExecGrabaConfiguracion("_SyncDBDates", value)
        End Set
    End Property


    'Conexiones a la Base de datos 
#Region "MSSQLCONEXION"
    'IP o Nombre del servidor
    Public _Servidor As String = ConfigurationManager.AppSettings.Get("_Servidor")
    'Usuario de la base de datos
    Public _Usuario As String = ConfigurationManager.AppSettings.Get("_Usuario")
    'Nombre de la base de datos
    Public _DataBase As String = ConfigurationManager.AppSettings.Get("_DataBase")
    'Contraseña para la base de datos
    Public _Pass As String = ConfigurationManager.AppSettings.Get("_Pass")
    'Puerto del SQL
    Public _Puerto As Integer = ConfigurationManager.AppSettings.Get("_Puerto")
    'Cadena de Conexion
    Public _Conexion As String = String.Format("SERVER={0},{1};DATABASE={2};UID={3};PASSWORD={4};Connection Timeout=5;Encrypt=True;TrustServerCertificate=True", _Servidor, _Puerto, _DataBase, _Usuario, dbEncrypt.Decrypt(_Pass))

    Public _ConexionLocal As String = String.Format("Data Source=(localdb)\v11.0;AttachDbFilename=" & Application.StartupPath & "\DataFiles\SyncDB.mdf;Integrated Security=True")
    'Instalaciamos la Clase para podernos a la base de datos
    Public dbSQL As New clSQL(_Conexion, G_THEME_NAME)
#End Region

    Public _Reiniciar As Boolean = False

    ''' <summary>
    ''' Control que llevara el tiempo de inactividad de la aplicacion
    ''' </summary>
    ''' <remarks></remarks>
    Public TimerClose As New Timer
    Public startTime As DateTime

    ''' <summary>
    ''' Retorna la version actual de la aplicacion, no funciona en modo debug
    ''' </summary>
    ''' <returns>String</returns>
    ''' <remarks></remarks>
    Public Function Version_Aplicacion() As String
        Dim verDeployed As System.Version
        Dim var_str_version As String = ""
        If (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed) Then
            verDeployed = My.Application.Deployment.CurrentVersion
            var_str_version = String.Format(CultureInfo.InvariantCulture, "{0}", verDeployed.ToString)
        Else
            var_str_version = String.Format(CultureInfo.InvariantCulture, "{0}", My.Application.Info.Version.ToString)
        End If

        Return var_str_version
    End Function

     ''' <summary>
    ''' Funcion que genera una cadena aleatoria para generacion de password al momento de dar recordar contraseña
    ''' </summary>
    ''' <param name="length">Tamaño de la cadena a generar</param>
    ''' <returns>Cadena aleatoria</returns>
    ''' <remarks></remarks>
    Public Function CadenaAleatoria(ByVal length As Integer) As String
        Dim sb As New System.Text.StringBuilder
        Dim chars() As String = {"a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", _
               "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "X", _
               "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "$", "-", "&", "+", "!", "_", ".", "@"}
        Dim upperBound As Integer = UBound(chars)

        For x As Integer = 1 To length
            sb.Append(chars(Int(Rnd() * upperBound)))
        Next

        Return sb.ToString

    End Function

   ''' <summary>
    ''' Funcion para Obtener el nombre del servidor por medio de la IP
    ''' </summary>
    ''' <param name="IP">Direccion IP</param>
    ''' <returns>Hostname</returns>
    ''' <remarks></remarks>
    Public Function GetHostNameFromIP(ByRef IP As String) As String
        Dim strHostname As String
        strHostname = System.Net.Dns.GetHostName(IP)
        Return strHostname
    End Function

''' <summary>
    ''' Funcion de liberacion de memoria
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ClearMemory()
        Try
            Dim Mem As Process
            Mem = Process.GetCurrentProcess()
            SetProcessWorkingSetSize(Mem.Handle, -1, -1)
        Catch ex As Exception
            'Control de errores
        End Try
    End Sub

    ''' <summary>
    ''' Metodo para grabar la configuracion en el app.config
    ''' </summary>
    ''' <param name="_Parameter"></param>
    ''' <param name="_Valor"></param>
    ''' <remarks></remarks>
    Public Sub ExecGrabaConfiguracion(ByVal _Parameter As String, ByVal _Valor As String)
        Try
            Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)
            config.AppSettings.Settings(_Parameter).Value = _Valor
            config.Save(ConfigurationSaveMode.Modified)
            ConfigurationManager.RefreshSection("appSettings")
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

    Public Function fncDate(ByVal _Value As Date) As String
        Dim _return As String

        _return = _Value.ToString("dd/MM/yyyy HH:mm:ss")

        Return _return
    End Function



#Region "RDP Status"
    Public RDP_STAT_CONECT As String = "Conectado"
    Public RDP_STAT_DISCONECT As String = "Deconectado"
    Public RDP_STAT_CONECTING As String = "Conectando"
    Public RDP_STAT_SELECT As String = "Seleccionado"
    Public RDP_STAT_PARENT As String = "Padre"
    Public RDP_STAT_CONECT_LN As String = "Conectado Terminal"
    Public RDP_STAT_DISCONECT_LN As String = "Desconectao Terminal"
    Public RDP_STAT_CONECTING_LN As String = "Conectando Terminal"
    Public RDP_STAT_SELECT_LN As String = "Selecionado Terminal"
#End Region

End Module
