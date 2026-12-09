using BookStore.BillingService.Application.Interfaces;
using BookStore.BillingService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.BillingService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
