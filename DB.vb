Imports Microsoft.Data.SqlClient

Module DbConnect
    ' Change Server= to YOUR SQL Server name
    Public ConString As String =
        "Server=localhost\SQLEXPRESS;Database=kazikwisha;Integrated Security=True;TrustServerCertificate=True"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConString)
    End Function
End Module