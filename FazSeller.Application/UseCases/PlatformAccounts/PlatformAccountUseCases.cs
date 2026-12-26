
using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.Companies;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Application.UseCases.Platforms;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.PlatformAccounts
{
    public class PlatformAccountUseCases : IPlatformAccountUseCases
    {
        private readonly IPlatformAccountRepository _platformAccountRepository;
        private readonly IPlatformRepository _platformRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IListingPricingService _listingPricing;
        private readonly IUnitOfWork _unitOfWork;

        public PlatformAccountUseCases(
            IPlatformAccountRepository platformAccountRepository,
            IPlatformRepository platformRepository,
            ISubscriptionRepository subscriptionRepository,
            IEncryptionService encryptionService,
            IWarehouseRepository warehouseRepository,
            IListingPricingService listingPricing,
            IUnitOfWork unitOfWork)
        {
            _platformAccountRepository = platformAccountRepository;
            _platformRepository = platformRepository;
            _subscriptionRepository = subscriptionRepository;
            _encryptionService = encryptionService;
            _warehouseRepository = warehouseRepository;
            _listingPricing = listingPricing;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<PlatformAccountResponse>> GetByCompanyIdAsync(long companyId, CancellationToken ct = default)
        {
            var accounts = await _platformAccountRepository.GetByCompanyIdAsync(companyId, ct);
            return accounts.Select(MapToResponse).ToList();
        }

        public async Task<PlatformAccountResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            return MapToResponse(account);
        }

        public async Task<PlatformAccountResponse> CreateAsync(long companyId, CreatePlatformAccountRequest request, CancellationToken ct = default)
        {
            var platform = await _platformRepository.GetByIdAsync(request.PlatformId, ct)
                ?? throw new NotFoundException($"La plataforma con ID {request.PlatformId} no fue encontrada.");

            // FazSeller decide qué plataformas están disponibles
            if (!platform.IsActive)
                throw new ConflictException($"La plataforma '{platform.Name}' no está disponible.");

            var subscription = await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct)
                ?? throw new ConflictException($"La empresa con ID {companyId} no tiene una suscripción activa.");

            var currentCount = await _platformAccountRepository.CountActiveByCompanyIdAsync(companyId, ct);

            if (currentCount >= subscription.Plan.MaxPlatformAccounts)
                throw new ConflictException(
                    $"Alcanzaste el límite de {subscription.Plan.MaxPlatformAccounts} cuenta(s) de plataforma permitidas por tu plan '{subscription.Plan.Name}'. " +
                    "Actualiza tu plan para agregar más.");

            string? encryptedCredentials = null;
            if (!string.IsNullOrWhiteSpace(request.Credentials))
                encryptedCredentials = _encryptionService.Encrypt(request.Credentials);

            var account = PlatformAccount.Create(companyId, request.PlatformId, request.Name, encryptedCredentials);

            _platformAccountRepository.Add(account);
            await _unitOfWork.SaveChangesAsync(ct);

            var created = await _platformAccountRepository.GetByIdAsync(account.Id, companyId, ct);
            return MapToResponse(created!);
        }

        public async Task<PlatformAccountResponse> UpdateCredentialsAsync(long id, long companyId, UpdatePlatformAccountCredentialsRequest request, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            var encrypted = _encryptionService.Encrypt(request.Credentials);
            account.UpdateCredentials(encrypted);

            _platformAccountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(account);
        }

        public async Task<PlatformAccountResponse> RenameAsync(long id, long companyId, RenamePlatformAccountRequest request, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            account.Rename(request.Name);

            _platformAccountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(account);
        }

        public async Task<PlatformAccountResponse> UpdateSettingsAsync(
            long id, long companyId, UpdatePlatformAccountSettingsRequest request, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            if (request.WarehouseId is { } warehouseId && warehouseId != account.WarehouseId)
            {
                var warehouse = await _warehouseRepository.GetByIdAsync(warehouseId, companyId, ct);
                if (warehouse is null || !warehouse.IsActive)
                    throw new NotFoundException("No se encontró un almacén activo para la cuenta.");
            }

            account.SetSeller(request.SellerRuc, request.SellerLegalName);
            account.ConfigureSales(request.WarehouseId, request.FixedCost, request.PriceRounding);

            // La cuenta y sus publicaciones se guardan juntas
            await _listingPricing.RefreshByAccountAsync(
                companyId, account.Id, "Cambió la configuración de la cuenta", ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(account);
        }

        public async Task DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            account.Deactivate();

            _platformAccountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var account = await _platformAccountRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"La cuenta de plataforma con ID {id} no fue encontrada.");

            account.Activate();

            _platformAccountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        internal static PlatformAccountResponse MapToResponse(PlatformAccount account)
        {
            return new PlatformAccountResponse(
                account.Id,
                account.Name,
                HasCredentials: !string.IsNullOrWhiteSpace(account.Credentials),
                CompanyUseCases.MapToResponse(account.Company),
                PlatformUseCases.MapToResponse(account.Platform),
                IsActive: account.IsActive,
                account.SellerRuc,
                account.SellerLegalName,
                account.WarehouseId,
                account.FixedCost,
                account.PriceRounding);
        }
    }
}