
using FazSeller.Domain.Entities;

namespace FazSeller.Application.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<User>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default);
        void Add(User user);
        void Update(User user);
    }
}