namespace FreightForwarding.Domain.Entities;

public class SubscriptionPlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public int RequestLimitPerMonth { get; set; }
    public bool IsActive { get; set; }
}
