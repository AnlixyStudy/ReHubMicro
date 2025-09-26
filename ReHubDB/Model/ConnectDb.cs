using Npgsql;

namespace ReHubDB.Model;

public class ConnectDb
{
    public NpgsqlConnection connection { get; }
    public ConnectDb()
    {
        var connString = "Host=localhost;Port=5433;Username=postgres;Password=2323;Database=hospital";

        connection = new NpgsqlConnection(connString);
        connection.Open();

        Console.WriteLine("✅ Подключение успешно!");
    }

    ~ConnectDb()
    {
        connection.Close();
    }
}