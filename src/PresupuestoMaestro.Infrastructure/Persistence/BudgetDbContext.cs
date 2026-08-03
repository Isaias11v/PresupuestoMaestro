using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PresupuestoMaestro.Domain.Common;
using PresupuestoMaestro.Domain.Entities;

namespace PresupuestoMaestro.Infrastructure.Persistence;

/// <summary>
/// Contexto principal de EF Core. Fuerza snake_case global (tablas, columnas,
/// llaves, FKs e índices) derivado del nombre CLR, y convierte todo DateTime a
/// UTC para evitar el error nativo de Npgsql con 'timestamp with time zone'.
/// </summary>
public class BudgetDbContext : DbContext
{
    public BudgetDbContext(DbContextOptions<BudgetDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<MasterBudget> MasterBudgets => Set<MasterBudget>();
    public DbSet<BudgetDetail> BudgetDetails => Set<BudgetDetail>();
    public DbSet<BudgetStatusHistory> BudgetStatusHistory => Set<BudgetStatusHistory>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<GrupoProveedor> GruposProveedor => Set<GrupoProveedor>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("admindb");

        // ── Configuración de negocio (relaciones + índices) ──────────────
        modelBuilder.Entity<Account>(e =>
        {
            e.HasIndex(a => a.AccountCode).IsUnique();
            e.HasOne(a => a.ParentAccount).WithMany(a => a.ChildAccounts)
             .HasForeignKey(a => a.ParentAccountId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Department>(e => e.HasIndex(d => d.DepartmentCode).IsUnique());

        modelBuilder.Entity<CostCenter>(e =>
        {
            e.HasIndex(cc => cc.CostCenterCode).IsUnique();
            e.HasOne(cc => cc.Department).WithMany(d => d.CostCenters)
             .HasForeignKey(cc => cc.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MasterBudget>(e =>
        {
            e.HasIndex(mb => new { mb.FiscalYear, mb.AccountId, mb.DepartmentId, mb.CostCenterId }).IsUnique();
            e.HasOne(mb => mb.Account).WithMany(a => a.MasterBudgets)
             .HasForeignKey(mb => mb.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(mb => mb.Department).WithMany(d => d.MasterBudgets)
             .HasForeignKey(mb => mb.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(mb => mb.CostCenter).WithMany(cc => cc.MasterBudgets)
             .HasForeignKey(mb => mb.CostCenterId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BudgetDetail>(e =>
        {
            e.HasIndex(bd => new { bd.MasterBudgetId, bd.Month }).IsUnique();
            e.HasOne(bd => bd.MasterBudget).WithMany(mb => mb.BudgetDetails)
             .HasForeignKey(bd => bd.MasterBudgetId).OnDelete(DeleteBehavior.Cascade);
        });

        // Auditoría inmutable de transiciones (solo INSERT)
        modelBuilder.Entity<BudgetStatusHistory>(e =>
        {
            e.HasKey(h => h.BudgetStatusHistoryId);
            e.HasIndex(h => h.MasterBudgetId);
            e.HasOne(h => h.MasterBudget).WithMany()
             .HasForeignKey(h => h.MasterBudgetId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.HasKey(n => n.NotificationId);
            e.HasIndex(n => new { n.Recipient, n.IsRead });
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.HasOne(u => u.Department).WithMany()
             .HasForeignKey(u => u.DepartmentId).OnDelete(DeleteBehavior.SetNull);
            e.Property(u => u.Role).HasConversion<string>();
        });

        // Tabla existente — no tocar con migraciones
        modelBuilder.Entity<GrupoProveedor>(e =>
        {
            e.ToTable("cat_grupo_proveedor", "admindb", t => t.ExcludeFromMigrations());
            e.HasKey(g => g.Clave);
        });

        ApplySnakeCaseNaming(modelBuilder);
        ApplyUtcDateTimeConversion(modelBuilder);
    }

    // ── snake_case global: tablas, columnas, llaves, FKs e índices ───────
    private static void ApplySnakeCaseNaming(ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));

            foreach (var property in entity.GetProperties())
                property.SetColumnName(ToSnakeCase(property.Name)); // deriva del nombre CLR

            foreach (var key in entity.GetKeys())
                key.SetName(ToSnakeCase(key.GetName()!));

            foreach (var fk in entity.GetForeignKeys())
                fk.SetConstraintName(ToSnakeCase(fk.GetConstraintName()!));

            foreach (var index in entity.GetIndexes())
                index.SetDatabaseName(ToSnakeCase(index.GetDatabaseName()!));
        }
    }

    // ── Fechas UTC: blinda contra el error de Npgsql con timestamptz ─────
    private static void ApplyUtcDateTimeConversion(ModelBuilder modelBuilder)
    {
        var utc = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v
               : v.Kind == DateTimeKind.Local ? v.ToUniversalTime()
               : DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        var utcNullable = new ValueConverter<DateTime?, DateTime?>(
            v => !v.HasValue ? v
               : v.Value.Kind == DateTimeKind.Utc ? v
               : v.Value.Kind == DateTimeKind.Local ? v.Value.ToUniversalTime()
               : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc),
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
            foreach (var p in entity.GetProperties())
            {
                if (p.ClrType == typeof(DateTime)) p.SetValueConverter(utc);
                else if (p.ClrType == typeof(DateTime?)) p.SetValueConverter(utcNullable);
            }
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var sb = new StringBuilder(input.Length + 8);
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (char.IsUpper(c))
            {
                if (i > 0 && input[i - 1] != '_' &&
                    (!char.IsUpper(input[i - 1]) || (i + 1 < input.Length && char.IsLower(input[i + 1]))))
                    sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            else sb.Append(c);
        }
        return sb.ToString();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = DateTime.UtcNow;
            else if (entry.State == EntityState.Modified) entry.Entity.LastModifiedAt = DateTime.UtcNow;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
