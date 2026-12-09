using BookStore.UserService.Application.Interfaces;
using BookStore.UserService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.UserService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, Services.UserService>();
        services.AddScoped<IAddressService, AddressService>();
        return services;
    }
}
