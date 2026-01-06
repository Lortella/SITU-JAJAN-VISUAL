Imports MySql.Data.MySqlClient

Module DBConnection

    Public Function GetConnection() As MySqlConnection
        Dim connString As String =
            "server=localhost;" &
            "user id=root;" &
            "password=;" &
            "database=db_situ_jajan;" &
            "port=3306;"

        Return New MySqlConnection(connString)
    End Function

End Module
