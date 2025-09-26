using Npgsql;

namespace ReHubDB.Model;

public class InsertData
{
    private readonly NpgsqlConnection _connection;

    public InsertData(ConnectDb db)
    {
        _connection = db.connection;
    }

    public void InsertPatient(string name, string lastName, DateTime birthDay)
    {
        string sql = @"INSERT INTO Patients 
                    (Name, LastName, SecondName, Email, PhoneNumber, MedicalRecords, BirthDay, GenderId) 
             VALUES (@name, @lastName, @SecondName, @Email, @PhoneNumber, @birthDay, @GenderId);";

        using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("lastName", lastName);
        cmd.Parameters.AddWithValue("birthDay", birthDay);

        cmd.ExecuteNonQuery();

        Console.WriteLine($"✅ Пациент {name} {lastName} добавлен");
    }
    public void InsertDoctor(string name, string lastName, DateTime birthDay)
    {
        string sql = @"INSERT INTO Doctor 
                    (Name, LastName, SecondName, Email, PhoneNumber, Post, GenderId, Department) 
             VALUES (@name, @lastName, @birthDay, @SecondName, @Email, @PhoneNumber, @Post, @GenderId, @Department);";

        using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("lastName", lastName);
        cmd.Parameters.AddWithValue("birthDay", birthDay);

        cmd.ExecuteNonQuery();

        Console.WriteLine($"✅ Врач {name} {lastName} добавлен");
    }
    public void InsertMedicalRecords(string name, string lastName, DateTime birthDay)
    {
        string sql = "INSERT INTO MedicalRecords (Name, LastName, BirthDay) VALUES (@name, @lastName, @birthDay);";

        using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("lastName", lastName);
        cmd.Parameters.AddWithValue("birthDay", birthDay);

        cmd.ExecuteNonQuery();

        Console.WriteLine($"✅ Врач {name} {lastName} добавлен");
    }
    public void InsertAppointment(string name, string lastName, DateTime birthDay)
    {
        string sql = "INSERT INTO Appointment (Name, LastName, BirthDay) VALUES (@name, @lastName, @birthDay);";

        using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("lastName", lastName);
        cmd.Parameters.AddWithValue("birthDay", birthDay);

        cmd.ExecuteNonQuery();

        Console.WriteLine($"✅ Врач {name} {lastName} добавлен");
    }
    
}