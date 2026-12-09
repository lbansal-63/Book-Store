using BookStore.BooksService.Application.Interfaces;
using BookStore.BooksService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.BooksService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IReviewService, ReviewService>();
        return services;
    }
}
