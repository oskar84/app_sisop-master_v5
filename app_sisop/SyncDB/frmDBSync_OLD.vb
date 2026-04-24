Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Synchronization
Imports Microsoft.Synchronization.Data
Imports Microsoft.Synchronization.Data.SqlServer
Imports System.Threading

Public Class FrmDBSync

    Private Sub FrmDBSync_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        wConsole("Revisando archivo de Base de datos: " & Application.StartupPath & "\DataFiles\SyncDB.mdf")
        If IO.File.Exists(Application.StartupPath & "\DataFiles\SyncDB.mdf") Then
            wConsole("Archivo de base de datos encontrado")
        Else
            wConsole("Archivo de base de datos no encontrado")
        End If
        Timer1.Enabled = True
        Timer1.Start()
    End Sub

    Private Sub SyncDB(ByVal _Table As String, ByVal _Option As SyncDirectionOrder)
        Try
            wConsole("Enlazando Tabla: " & _Table)
            '_Table = "dbo." & _Table
            ' Connection to on  SQL Server database
            Dim serverConn As New SqlConnection(_Conexion)
            wConsole("Conectando con DB Server")
            ' Connection to SQL client database
            Dim clientConn As New SqlConnection(_ConexionLocal)
            wConsole("Conectando con DB Local")

            'Limpiamos La tabla a sincronizar
            Console.WriteLine("Limpiando Tabla")
            Dim _SQL As New SqlCommand("IF OBJECT_ID('dbo." & _Table & "', 'U') IS NOT NULL  DROP TABLE dbo." & _Table & "; ", clientConn)
            wConsole("Conexion DB Local")
            clientConn.Open()
            wConsole("Limpiando base de datos local")
            _SQL.ExecuteNonQuery()
            wConsole("Se termina de Limpiar la tabla", True)


            ' Create a scope named "product" and add tables to it.
            Dim serverScope As New DbSyncScopeDescription(_Table)

            Dim _DatatableTable As New DataTable
            _DatatableTable = dbSQL.fncSchemaTable(_Table)

            ' Select the colums to be included in the Collection Object
            Dim includeColumns As New Collection(Of String)()

            For Each _Row As DataRow In _DatatableTable.Rows
                includeColumns.Add(_Row.Item(0))
            Next

            ' Define the Products table.
            Dim ServerDescription As DbSyncTableDescription = SqlSyncDescriptionBuilder.GetDescriptionForTable("dbo." & _Table, includeColumns, serverConn)

            ' Add the Table to the scope object.    
            serverScope.Tables.Add(ServerDescription)

            ' Create a provisioning object for "product" and apply it to the on-premise database if one does not exist.
            Dim serverProvision As New SqlSyncScopeProvisioning(serverConn, serverScope)


            'Filter Rows for the ListPrice column
            'serverProvision.Tables("dbo.server").AddFilterColumn("ListPrice")
            'serverProvision.Tables("dbo.server").FilterClause = "[side].[ListPrice] < '600'"

            If Not serverProvision.ScopeExists(_Table) Then
                serverProvision.Apply()
            End If
            wConsole("Se crear el Server Provision", True)
            ' Provision the SQL client database from the on-premise SQL Server database if one does not exist.
            Dim clientProvision As New SqlSyncScopeProvisioning(clientConn, serverScope)

            If Not clientProvision.ScopeExists(_Table) Then
                clientProvision.Apply()
            End If
            wConsole("Se crear el Client Provision", True)

            '****************************************************
            wConsole("Sincronizando Tabla: " & _Table)
            ' Perform Synchronization between SQL Server and the SQL client.
            Dim syncOrchestrator As New SyncOrchestrator()

            ' Create provider for SQL Server
            Dim serverProvider As New SqlSyncProvider(_Table, serverConn)

            ' Set the command timeout and maximum transaction size for the SQL Azure provider.
            Dim clientProvider As New SqlSyncProvider(_Table, clientConn)

            ' Set Local provider of SyncOrchestrator to the server provider
            syncOrchestrator.LocalProvider = serverProvider

            ' Set Remote provider of SyncOrchestrator to the client provider
            syncOrchestrator.RemoteProvider = clientProvider

            ' Set the direction of SyncOrchestrator session to Upload and Download
            syncOrchestrator.Direction = _Option

            ' Create SyncOperations Statistics Object
            Dim syncStats As SyncOperationStatistics = syncOrchestrator.Synchronize()

            ' Display the Statistics
            wConsole("Start Time: " + syncStats.SyncStartTime, True)
            wConsole("Total Changes Uploaded: " & syncStats.UploadChangesTotal.ToString, True)
            wConsole("Total Changes Downloaded: " & syncStats.DownloadChangesTotal.ToString, True)
            wConsole("Complete Time: " & syncStats.SyncEndTime.ToString, True)

            '************************************************************
            wConsole("Desenlazando Tabla: " & _Table, True)
            ' Create Scope Deprovisioning for Sql Server and SQL client.
            Dim serverSqlDepro As New SqlSyncScopeDeprovisioning(serverConn)
            Dim clientSqlDepro As New SqlSyncScopeDeprovisioning(clientConn)

            ' Remove the scope from SQL Server remove all synchronization objects.
            serverSqlDepro.DeprovisionScope(_Table)
            serverSqlDepro.DeprovisionStore()

            ' Remove the scope from SQL client and remove all synchronization objects.
            clientSqlDepro.DeprovisionScope(_Table)
            clientSqlDepro.DeprovisionStore()

            ' Shut down database connections.
            serverConn.Close()
            serverConn.Dispose()
            clientConn.Close()
            clientConn.Dispose()
        Catch ex As Exception
            dbSQL.Mensaje(ex)
            wConsole(ex.Message.ToString, True)
        End Try
    End Sub


    Delegate Sub StringInvokewConsole([text] As String, [param] As Boolean)
    Private Sub wConsole(ByVal _Param As String, Optional _Sub As Boolean = False)
        If Me.txtConsole.InvokeRequired Then
            Dim d As New StringInvokewConsole(AddressOf wConsole)
            Me.Invoke(d, New Object() {_Param})
        Else
            If Not _Sub Then
                txtConsole.AppendText("- " & _Param & vbCrLf)
            Else
                txtConsole.AppendText(" └ " & _Param & vbCrLf)
            End If
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Timer1.Enabled = False
        SyncAction()

    End Sub

    Private Sub SyncAction()
        Try
            wConsole("Sincronizacion Iniciada")
            SyncDB("usuario", SyncDirectionOrder.Upload)
            SyncDB("server", SyncDirectionOrder.Upload)
            SyncDB("company", SyncDirectionOrder.Upload)
            SyncDB("network", SyncDirectionOrder.Upload)
            SyncDB("account", SyncDirectionOrder.Upload)
            SyncDB("workgroup_usuario", SyncDirectionOrder.Upload)
            SyncDB("workgroup", SyncDirectionOrder.Upload)
            SyncDB("operative_system", SyncDirectionOrder.Upload)
            SyncDB("architecture", SyncDirectionOrder.Upload)
            SyncDB("workgroup_server", SyncDirectionOrder.Upload)

            wConsole("Sincronizacion finalizada")
        Catch ex As Exception
            dbSQL.Mensaje(ex)
        End Try
    End Sub

End Class


