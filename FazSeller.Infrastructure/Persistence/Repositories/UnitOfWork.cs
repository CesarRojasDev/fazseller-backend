using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) => _context = context;

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            // Dos registros simultáneos pueden pasar la validación previa y chocar en el índice único
            catch (DbUpdateException ex) when (DuplicateMessage(ex) is { } message)
            {
                throw new ConflictException(message);
            }
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await action();
            await transaction.CommitAsync(ct);
        }

        private static string? DuplicateMessage(DbUpdateException ex) =>
            ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg
                ? pg.ConstraintName switch
                {
                    "ix_products_company_id_sku" => "Ya existe un producto con ese SKU en esta empresa.",
                    "ix_categories_company_id_name" => "Ya existe una categoría con ese nombre.",
                    "ix_sku_rules_company_id_prefix" => "Ese prefijo ya se usa en otra categoría o en la regla de la empresa.",
                    "ix_sku_rules_category_id" => "La categoría ya tiene una regla de SKU. Vuelve a cargarla.",
                    "ix_catalogs_company_id_name" => "Ya existe un catálogo con ese nombre.",
                    _ => null
                }
                : null;
    }
}