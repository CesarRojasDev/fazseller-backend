
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazSeller.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Users.AsNoTracking().ToListAsync(ct);
        }
        

        public async Task<IReadOnlyList<User>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default)
        {
            return await _db.Users.AsNoTracking()
                                .Where(u => u.CompanyId == companyId)
                                .ToListAsync(ct);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public void Update(User user)
        {
            _db.Users.Update(user);
        }
    }
}