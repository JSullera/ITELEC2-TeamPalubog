using System.Data;
using Microsoft.Data.SqlClient;
using StudentCrud.Security;

namespace StudentCrud.Data;

public sealed class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public bool Authenticate(string username, string password)
    {
        const string sql = "SELECT Salt, Hash FROM dbo.Users WHERE Username = @Username;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        connection.Open();

        using SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow);
        if (!reader.Read())
        {
            return false;
        }

        byte[] salt = (byte[])reader[0];
        byte[] storedHash = (byte[])reader[1];
        if (salt.Length != PasswordHelper.SaltSize || storedHash.Length != PasswordHelper.HashSize)
        {
            throw new InvalidDataException("The stored password hash has an invalid format.");
        }

        return PasswordHelper.VerifyPassword(password, salt, storedHash);
    }

    internal void Register(string username, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(password);
        if (username.Length > 50)
        {
            throw new ArgumentException("Username must be 50 characters or fewer.", nameof(username));
        }

        if (password.Length < 12)
        {
            throw new ArgumentException("Password must be at least 12 characters long.", nameof(password));
        }

        byte[] salt = PasswordHelper.GenerateSalt();
        byte[] hash = PasswordHelper.HashPassword(password, salt);
        const string sql = "INSERT INTO dbo.Users (Username, Salt, Hash) VALUES (@Username, @Salt, @Hash);";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        command.Parameters.Add("@Salt", SqlDbType.VarBinary, PasswordHelper.SaltSize).Value = salt;
        command.Parameters.Add("@Hash", SqlDbType.VarBinary, PasswordHelper.HashSize).Value = hash;
        connection.Open();
        if (command.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("The account was not created exactly once.");
        }
    }
}
