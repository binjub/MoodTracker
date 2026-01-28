using MoodTracker.Config;
using MoodTracker.Domain.Entities;
using MoodTracker.Domain.Repositories;

namespace MoodTracker.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DatabaseConfig _databaseConfig;

    public UserRepository(DatabaseConfig databaseConfig)
    {
        _databaseConfig = databaseConfig;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<User>().FirstOrDefaultAsync(u => u.Id == id);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<User>()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<User>()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.Table<User>().ToListAsync();
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> AddAsync(User user)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.InsertAsync(user);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> UpdateAsync(User user)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.UpdateAsync(user);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<int> DeleteAsync(int id)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            return await connection.DeleteAsync<User>(id);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> ExistsAsync(string username, string email)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var count = await connection.Table<User>()
                .CountAsync(u => u.Username.ToLower() == username.ToLower() ||
                               u.Email.ToLower() == email.ToLower());
            return count > 0;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var count = await connection.Table<User>()
                .CountAsync(u => u.Username.ToLower() == username.ToLower());
            return count > 0;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var connection = _databaseConfig.GetConnection();
        try
        {
            var count = await connection.Table<User>()
                .CountAsync(u => u.Email.ToLower() == email.ToLower());
            return count > 0;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }
}