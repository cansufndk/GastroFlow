using GastroFlow.Application.Services;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;
using GastroFlow.Persistence.DTOs;
using GastroFlow.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace GastroFlow.Persistence;

// Dependency Injection yapılandırmasını tek bir yerde toplar.
public static class DependencyInjection
{
    public static IServiceCollection AddGastroFlow(
        this IServiceCollection services,
        string dataDirectory
    )
    {
        // Veri klasörü mevcut değilse oluşturulur.
        Directory.CreateDirectory(dataDirectory);

        // Kategori repository bağlantısı.
        services.AddSingleton<IRepository<Category>>(
            new MappedRepository<Category, CategoryDto>(
                new JsonRepository<CategoryDto>(dataDirectory, "categories.json", dto => dto.Id),
                CategoryDto.FromDomain,
                dto => dto.ToDomain()
            )
        );

        // Menü repository bağlantısı.
        services.AddSingleton<IRepository<MenuItem>>(
            new MappedRepository<MenuItem, MenuItemDto>(
                new JsonRepository<MenuItemDto>(dataDirectory, "menu.json", dto => dto.Id),
                MenuItemDto.FromDomain,
                dto => dto.ToDomain()
            )
        );

        // Sipariş repository bağlantısı.
        services.AddSingleton<IRepository<Order>>(
            new MappedRepository<Order, OrderDto>(
                new JsonRepository<OrderDto>(dataDirectory, "orders.json", dto => dto.Id),
                OrderDto.FromDomain,
                dto => dto.ToDomain()
            )
        );

        // Application servislerini sisteme kaydeder.
        services.AddScoped<CategoryService>();
        services.AddScoped<MenuService>();
        services.AddScoped<OrderService>();
        services.AddScoped<OrderPricingService>();
        services.AddScoped<ReportService>();
        // Veri bütünlüğü kontrol servisini sisteme kaydeder.
        services.AddScoped<DataIntegrityService>();

        return services;
    }
}
