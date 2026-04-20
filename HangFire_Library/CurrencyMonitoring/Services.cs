using CurrencyMonitoring.Models;

namespace CurrencyMonitoring.Services;

public interface IEmailService
{
    Task SendCurrencyAlertAsync(User user, UserAlert alert, CurrencyRate rate);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendCurrencyAlertAsync(User user, UserAlert alert, CurrencyRate rate)
    {
        _logger.LogInformation(
            $"Email sent to {user.Email}: Currency {alert.CurrencyCode} reached target rate {alert.TargetRate}. Current rate: {rate.Rate}");
        
        return Task.CompletedTask;
    }
}

public interface ICurrencyService
{
    Task<decimal> GetCurrentRateAsync(string currencyCode);
}

public class CurrencyService : ICurrencyService
{
    private static readonly Random Random = new();
    private readonly ILogger<CurrencyService> _logger;

    public CurrencyService(ILogger<CurrencyService> logger)
    {
        _logger = logger;
    }

    public Task<decimal> GetCurrentRateAsync(string currencyCode)
    {
        var baseRate = currencyCode switch
        {
            "USD" => 41.50m,
            "EUR" => 45.00m,
            _ => 1.00m
        };

        var fluctuation = Random.Next(-100, 100) / 100m;
        var rate = baseRate + fluctuation;

        _logger.LogInformation($"Rate for {currencyCode}: {rate}");
        
        return Task.FromResult(rate);
    }
}
