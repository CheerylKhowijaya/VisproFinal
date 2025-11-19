using MySql.Data.MySqlClient;

public class Koneksi
{
    public static MySqlConnection GetConn()
    {
        MySqlConnection conn = new MySqlConnection(
            "server=localhost;user id=root;password=;database=db_library;"
        );
        return conn;
    }
}
