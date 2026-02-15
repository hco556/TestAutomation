using Database.Configuration;
using Database.Models;

namespace Database.Repositories;

public class UserRepository : BaseRepository
{
    public UserRepository(DatabaseSettings settings) : base(settings)
    {
    }

    public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            ORDER BY Id";

        return await QueryAsync<UserModel>(sql);
    }

    public async Task<UserModel?> GetUserByIdAsync(int userId)
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            WHERE Id = @Id";

        return await QuerySingleOrDefaultAsync<UserModel>(sql, new { Id = userId });
    }

    public async Task<UserModel?> GetUserByUsernameAsync(string username)
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            WHERE Username = @Username";

        return await QuerySingleOrDefaultAsync<UserModel>(sql, new { Username = username });
    }

    public async Task<UserModel?> GetUserByEmailAsync(string email)
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            WHERE Email = @Email";

        return await QuerySingleOrDefaultAsync<UserModel>(sql, new { Email = email });
    }

    public async Task<int> CreateUserAsync(UserModel user)
    {
        const string sql = @"
            INSERT INTO Users (Username, Email, FirstName, LastName, Status, CreatedAt)
            VALUES (@Username, @Email, @FirstName, @LastName, @Status, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);"; // SQL Server specific

        var userId = await ExecuteScalarAsync<int>(sql, new
        {
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Status,
            CreatedAt = DateTime.UtcNow
        });

        return userId;
    }

    public async Task<bool> UpdateUserAsync(UserModel user)
    {
        const string sql = @"
            UPDATE Users
            SET Username = @Username,
                Email = @Email,
                FirstName = @FirstName,
                LastName = @LastName,
                Status = @Status,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        var affectedRows = await ExecuteAsync(sql, new
        {
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Status,
            UpdatedAt = DateTime.UtcNow
        });

        return affectedRows > 0;
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        var affectedRows = await ExecuteAsync(sql, new { Id = userId });
        return affectedRows > 0;
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        const string sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
        var count = await ExecuteScalarAsync<int>(sql, new { Username = username });
        return count > 0;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
        var count = await ExecuteScalarAsync<int>(sql, new { Email = email });
        return count > 0;
    }

    public async Task<IEnumerable<UserModel>> GetUsersByStatusAsync(string status)
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            WHERE Status = @Status
            ORDER BY Id";

        return await QueryAsync<UserModel>(sql, new { Status = status });
    }

    public async Task<bool> UpdateLastLoginAsync(int userId)
    {
        const string sql = @"
            UPDATE Users
            SET LastLoginAt = @LastLoginAt
            WHERE Id = @Id";

        var affectedRows = await ExecuteAsync(sql, new
        {
            Id = userId,
            LastLoginAt = DateTime.UtcNow
        });

        return affectedRows > 0;
    }

    public async Task<IEnumerable<UserModel>> SearchUsersAsync(string searchTerm)
    {
        const string sql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            WHERE Username LIKE @SearchTerm 
               OR Email LIKE @SearchTerm
               OR FirstName LIKE @SearchTerm
               OR LastName LIKE @SearchTerm
            ORDER BY Username";

        return await QueryAsync<UserModel>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }

    public async Task<(IEnumerable<UserModel> Users, int TotalCount)> GetPaginatedUsersAsync(int page, int pageSize)
    {
        var offset = (page - 1) * pageSize;

        const string countSql = "SELECT COUNT(*) FROM Users";
        var totalCount = await ExecuteScalarAsync<int>(countSql);

        const string dataSql = @"
            SELECT Id, Username, Email, FirstName, LastName, 
                   Status, CreatedAt, UpdatedAt, LastLoginAt
            FROM Users
            ORDER BY Id
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY";

        var users = await QueryAsync<UserModel>(dataSql, new { Offset = offset, PageSize = pageSize });

        return (users, totalCount);
    }
}