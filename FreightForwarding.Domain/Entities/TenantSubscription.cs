namespace FreightForwarding.Domain.Entities;

public class TenantSubscription
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int SubscriptionPlanId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
