namespace FreightForwarding.Domain.Entities;

public class ContactMessage
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsProcessed { get; set; }
}
