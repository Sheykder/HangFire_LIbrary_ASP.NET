using CurrencyMonitoring.Repositories;
using CurrencyMonitoring.Services;

namespace CurrencyMonitoring.Jobs;

public class CurrencyCheckJob
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrencyRateRepository _currencyRateRepository;
    private readonly IUserAlertRepository _userAlertRepository;
    private readonly IEmailService _emailService;
    private readonly ICurrencyService _currencyService;
    private readonly ILogger<CurrencyCheckJob> _logger;

    public CurrencyCheckJob(
        IUserRepository userRepository,
        ICurrencyRateRepository currencyRateRepository,
        IUserAlertRepository userAlertRepository,
        IEmailService emailService,
        ICurrencyService currencyService,
        ILogger<CurrencyCheckJob> logger)
    {
        _userRepository = userRepository;
        _currencyRateRepository = currencyRateRepository;
        _userAlertRepository = userAlertRepository;
        _emailService = emailService;
        _currencyService = currencyService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Starting currency check job");

        try
        {
            var alerts = await _userAlertRepository.GetActiveAlertsAsync();
            var currencies = alerts.Select(a => a.CurrencyCode).Distinct();

            foreach (var currencyCode in currencies)
            {
                var currentRate = await _currencyService.GetCurrentRateAsync(currencyCode);
                var rateRecord = await _currencyRateRepository.GetByCurrencyCodeAsync(currencyCode);

                if (rateRecord != null)
                {
                    rateRecord.Rate = currentRate;
                    await _currencyRateRepository.UpdateAsync(rateRecord);
                }

                var currencyAlerts = alerts.Where(a => a.CurrencyCode == currencyCode).ToList();

                foreach (var alert in currencyAlerts)
                {
                    if (currentRate >= alert.TargetRate)
                    {
                        var user = await _userRepository.GetByIdAsync(alert.UserId);
                        if (user != null)
                        {
                            await _emailService.SendCurrencyAlertAsync(user, alert, rateRecord!);
                            alert.IsActive = false;
                            await _userAlertRepository.UpdateAsync(alert);
                            _logger.LogInformation($"Alert {alert.Id} deactivated for user {user.Email}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in currency check job");
        }
    }
}
