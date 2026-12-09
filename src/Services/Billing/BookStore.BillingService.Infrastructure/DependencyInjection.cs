using BookStore.BillingService.Application.Interfaces;
using BookStore.BillingService.Domain.Interfaces;
using BookStore.BillingService.Infrastructure.Clients;
using BookStore.BillingService.Infrastructure.Persistence;
using BookStore.BillingService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.BillingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BillingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        services.AddHttpContextAccessor();
        services.AddTransient<JwtForwardingHandler>();

        var userServiceUrl = configuration["ServiceUrls:UserService"] ?? "http://localhost:5268";
        var booksServiceUrl = configuration["ServiceUrls:BooksService"] ?? "http://localhost:5270";

        services.AddHttpClient<IUserServiceClient, UserServiceClient>(client =>
        {
            client.BaseAddress = new Uri(userServiceUrl.TrimEnd('/') + "/");
        }).AddHttpMessageHandler<JwtForwardingHandler>();

        services.AddHttpClient<IBooksServiceClient, BooksServiceClient>(client =>
        {
            client.BaseAddress = new Uri(booksServiceUrl.TrimEnd('/') + "/");
        }).AddHttpMessageHandler<JwtForwardingHandler>();

        return services;
    }

    public static void EnsureDatabaseCreated(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
        dbContext.Database.EnsureCreated();
    }
}
