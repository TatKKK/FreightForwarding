using FluentValidation;
using FreightForwarding.Application.Interfaces;
using FreightForwarding.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FreightForwarding.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICompanyContentService, CompanyContentService>();
        services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
        services.AddScoped<ITrainingCourseService, TrainingCourseService>();
        services.AddScoped<IContactService, ContactService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
