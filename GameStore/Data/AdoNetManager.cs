using Microsoft.Data.SqlClient;

namespace GameStore.Data;

public class AdoNetManager
{
    private readonly string connectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=GameStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // ========================================
    // 1. Показати всі ігри
    // ========================================

    public void ShowGames()
    {
        using SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        string sql = @"
            SELECT 
                g.Id,
                g.Title,
                g.Price,
                g.ReleaseYear,
                d.Name AS Developer
            FROM Games g
            INNER JOIN Developers d ON g.DeveloperId = d.Id";

        using SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("=== ADO.NET: ВСІ ІГРИ ===");
        Console.WriteLine();

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Id"]}. " +
                $"{reader["Title"]} | " +
                $"{reader["Price"]}$ | " +
                $"{reader["ReleaseYear"]} | " +
                $"{reader["Developer"]}");
        }
    }

    // ========================================
    // 2. Додати нову гру
    // ========================================

    public void AddGame(
        string title,
        decimal price,
        int releaseYear,
        int developerId)
    {
        using SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        string sql = @"
            INSERT INTO Games
                (Title, Price, ReleaseYear, DeveloperId)
            VALUES
                (@Title, @Price, @ReleaseYear, @DeveloperId)";

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@Price", price);
        command.Parameters.AddWithValue("@ReleaseYear", releaseYear);
        command.Parameters.AddWithValue("@DeveloperId", developerId);

        int rows = command.ExecuteNonQuery();

        Console.WriteLine();
        Console.WriteLine($"Додано записів: {rows}");
    }

    // ========================================
    // 3. Видалити гру
    // ========================================

    public void DeleteGame(int id)
    {
        using SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        string sql = "DELETE FROM Games WHERE Id = @Id";

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Id", id);

        int rows = command.ExecuteNonQuery();

        if (rows > 0)
            Console.WriteLine("Гру успішно видалено.");
        else
            Console.WriteLine("Гру з таким ID не знайдено.");
    }
}