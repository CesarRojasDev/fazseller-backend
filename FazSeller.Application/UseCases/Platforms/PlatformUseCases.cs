
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Platforms
{
    public class PlatformUseCases : IPlatformUseCases
    {
        private readonly IPlatformRepository _platformRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PlatformUseCases(IPlatformRepository platformRepository, IUnitOfWork unitOfWork)
        {
            _platformRepository = platformRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PlatformResponse> ActivateAsync(long id, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByIdAsync(id, ct);

            if (platform == null)
            {
                throw new KeyNotFoundException($"Platform with ID {id} not found.");
            }

            platform.Activate();

            _platformRepository.Update(platform);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(platform);
        }

        public async Task<PlatformResponse> CreateAsync(CreatePlatformRequest request, CancellationToken ct = default)
        {
            var exists = await _platformRepository.ExistsByCodeAsync(request.Code, ct);

            if (exists)
                throw new ConflictException($"Platform with code '{request.Code}' already exists.");

            var platform = Platform.Create(request.Code, request.Name);

            _platformRepository.Add(platform);

            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(platform);
        }

        public async Task<PlatformResponse> DeactivateAsync(long id, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByIdAsync(id, ct);

            if (platform is null)
                throw new NotFoundException($"Plataforma con ID {id} no fue encontrada.");

            platform.Deactivate();

            _platformRepository.Update(platform);

            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(platform);
        }

        public async Task<IReadOnlyList<PlatformResponse>> GetAllActiveAsync(CancellationToken ct = default)
        {
            var platforms = await _platformRepository.GetAllActiveAsync(ct);

            return platforms
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<IReadOnlyList<PlatformResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var platforms = await _platformRepository.GetAllAsync(ct);

            return platforms
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<PlatformResponse> GetByCodeAsync(string code, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByCodeAsync(code, ct) 
                ?? throw new NotFoundException($"Plataforma con código {code} no fue encontrada.");

            return MapToResponse(platform);
        }

        public async Task<PlatformResponse> GetByIdAsync(long id, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByIdAsync(id, ct) 
                ?? throw new NotFoundException($"Plataforma con ID {id} no fue encontrada.");
            
            return MapToResponse(platform);
        }

        public async Task<PlatformResponse> UpdateAsync(long id, UpdatePlatformRequest request, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByIdAsync(id, ct);

            if (platform is null)
                throw new NotFoundException($"Platform with ID {id} not found.");

            platform.Update(request.Name);

            _platformRepository.Update(platform);

            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(platform);
        }

        internal static PlatformResponse MapToResponse(Platform platform)
        {
            return new PlatformResponse(
                Id: platform.Id,
                Code: platform.Code,
                Name: platform.Name,
                IsActive: platform.IsActive
            );
        }
    }
}
