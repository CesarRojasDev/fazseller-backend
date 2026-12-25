
namespace FazSeller.Application.IRepository
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // Para operaciones con más de un guardado: si algo falla, se revierte todo
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct = default);
    }
}