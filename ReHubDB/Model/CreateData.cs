using Npgsql;

namespace ReHubDB.Model;

public class CreateData
{
    private readonly NpgsqlConnection _connection;

    public CreateData(ConnectDb db)
    {
        _connection = db.connection;
    }

    public void CreatePatientsTable()
    {
        string sql = @"
            CREATE TABLE IF NOT EXISTS Patients (
                Id SERIAL PRIMARY KEY,
                Name VARCHAR(100) NOT NULL,
                LastName VARCHAR(100) NOT NULL,
                BirthDay DATE
            );";

        using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.ExecuteNonQuery();

        Console.WriteLine("✅ Таблица Patients создана");
    }
}