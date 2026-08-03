using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PresupuestoMaestro.Application.Budgets;
using PresupuestoMaestro.Application.Interfaces;
using PresupuestoMaestro.Application.Notifications;
using PresupuestoMaestro.Infrastructure.Auth;
using PresupuestoMaestro.Infrastructure.Excel;
using PresupuestoMaestro.Infrastructure.Notifications;
using PresupuestoMaestro.Infrastructure.Persistence;
using PresupuestoMaestro.Infrastructure.Repositories;
using PresupuestoMaestro.Infrastructure.Services;

namespace PresupuestoMaestro.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── PostgreSQL + EF Core ────────────────────────────
        services.AddDbContext<BudgetDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly(typeof(BudgetDbContext).Assembly.FullName);
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "admindb");
                }));

        // ── Repositorios y Unit of Work ─────────────────────
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IMasterBudgetRepository, MasterBudgetRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ── Servicios de infraestructura ────────────────────
        services.AddScoped<IExcelBudgetImporter, ClosedXmlBudgetImporter>();
        services.AddScoped<INotificationService, DbNotificationService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<AuthAppService>();
        services.AddScoped<UserAppService>();

        // ── Casos de uso (Application) ──────────────────────
        services.AddScoped<BudgetAppService>();
        services.AddScoped<BudgetImportAppService>();
        services.AddScoped<NotificationAppService>();

        return services;
    }
}
