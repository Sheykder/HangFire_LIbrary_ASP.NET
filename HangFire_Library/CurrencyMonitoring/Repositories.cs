using CurrencyMonitoring.Models;

namespace CurrencyMonitoring.Repositories;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
}

public interface ICurrencyRateRepository
{
    Task<List<CurrencyRate>> GetAllAsync();
    Task<CurrencyRate?> GetByCurrencyCodeAsync(string code);
    Task UpdateAsync(CurrencyRate rate);
}

public interface IUserAlertRepository
{
    Task<List<UserAlert>> GetAllAsync();
    Task<List<UserAlert>> GetActiveAlertsAsync();
    Task UpdateAsync(UserAlert alert);
}

public class UserRepository : IUserRepository
{
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Name = "John", Email = "john@example.com" },
        new User { Id = 2, Name = "Jane", Email = "jane@example.com" },
        new User { Id = 3, Name = "Bob", Email = "bob@example.com" }
    };

    public Task<List<User>> GetAllAsync() => Task.FromResult(Users);

    public Task<User?> GetByIdAsync(int id) => Task.FromResult(Users.FirstOrDefault(u => u.Id == id));
}

public class CurrencyRateRepository : ICurrencyRateRepository
{
    private static readonly List<CurrencyRate> Rates = new()
    {
        new CurrencyRate { Id = 1, CurrencyCode = "USD", Rate = 41.50m, LastUpdated = DateTime.UtcNow },
        new CurrencyRate { Id = 2, CurrencyCode = "EUR", Rate = 45.00m, LastUpdated = DateTime.UtcNow }
    };

    public Task<List<CurrencyRate>> GetAllAsync() => Task.FromResult(Rates);

    public Task<CurrencyRate?> GetByCurrencyCodeAsync(string code) => 
        Task.FromResult(Rates.FirstOrDefault(r => r.CurrencyCode == code));

    public Task UpdateAsync(CurrencyRate rate)
    {
        var existing = Rates.FirstOrDefault(r => r.Id == rate.Id);
        if (existing != null)
        {
            existing.Rate = rate.Rate;
            existing.LastUpdated = DateTime.UtcNow;
        }
        return Task.CompletedTask;
    }
}

public class UserAlertRepository : IUserAlertRepository
{
    private static readonly List<UserAlert> Alerts = new()
    {
        new UserAlert { Id = 1, UserId = 1, CurrencyCode = "USD", TargetRate = 44.00m, IsActive = true },
        new UserAlert { Id = 2, UserId = 2, CurrencyCode = "USD", TargetRate = 42.00m, IsActive = true },
        new UserAlert { Id = 3, UserId = 3, CurrencyCode = "EUR", TargetRate = 46.00m, IsActive = true }
    };

    public Task<List<UserAlert>> GetAllAsync() => Task.FromResult(Alerts);

    public Task<List<UserAlert>> GetActiveAlertsAsync() => 
        Task.FromResult(Alerts.Where(a => a.IsActive).ToList());

    public Task UpdateAsync(UserAlert alert)
    {
        var existing = Alerts.FirstOrDefault(a => a.Id == alert.Id);
        if (existing != null)
        {
            existing.IsActive = alert.IsActive;
        }
        return Task.CompletedTask;
    }
}
