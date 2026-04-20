namespace CurrencyMonitoring.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class CurrencyRate
{
    public int Id { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public decimal Rate { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class UserAlert
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public decimal TargetRate { get; set; }
    public bool IsActive { get; set; }
}
