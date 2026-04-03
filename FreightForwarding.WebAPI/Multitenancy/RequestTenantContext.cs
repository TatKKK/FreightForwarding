using FreightForwarding.Application.Interfaces;

namespace FreightForwarding.WebAPI.Multitenancy;

public class RequestTenantContext : ITenantContext
{
    private int? _tenantId;

    public int TenantId => _tenantId ?? throw new InvalidOperationException("Tenant is not resolved for this request.");

    public void SetTenantId(int tenantId)
    {
        _tenantId = tenantId;
    }
}
