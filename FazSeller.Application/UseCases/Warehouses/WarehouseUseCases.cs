using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;

namespace FazSeller.Application.UseCases.Warehouses
{
    public class WarehouseUseCases : IWarehouseUseCases
    {
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseUseCases(IWarehouseRepository warehouseRepository, IUnitOfWork unitOfWork)
        {
            _warehouseRepository = warehouseRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<WarehouseResponse>> GetAllAsync(
            long companyId, bool includeInactive, CancellationToken ct = default) =>
            (await _warehouseRepository.GetAllAsync(companyId, includeInactive, ct))
                .Select(MapToResponse)
                .ToList();

        public async Task<WarehouseResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindAsync(id, companyId, ct));

        public async Task<WarehouseResponse> CreateAsync(
            long companyId, CreateWarehouseRequest request, CancellationToken ct = default)
        {
            await EnsureUniqueNameAsync(companyId, request.Name, null, ct);

            var current = await _warehouseRepository.GetDefaultAsync(companyId, ct);

            // El primer almacén de la empresa siempre es el principal
            var isDefault = request.IsDefault || current is null;
            var warehouse = Warehouse.Create(companyId, request.Name, request.Address, isDefault);

            if (isDefault)
                current?.RemoveDefault();

            _warehouseRepository.Add(warehouse);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(warehouse);
        }

        public async Task<WarehouseResponse> UpdateAsync(
            long id, long companyId, UpdateWarehouseRequest request, CancellationToken ct = default)
        {
            var warehouse = await FindAsync(id, companyId, ct);
            await EnsureUniqueNameAsync(companyId, request.Name, id, ct);

            warehouse.Update(request.Name, request.Address);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(warehouse);
        }

        public async Task<WarehouseResponse> SetDefaultAsync(long id, long companyId, CancellationToken ct = default)
        {
            var warehouse = await FindAsync(id, companyId, ct);

            if (!warehouse.IsActive)
                throw new ConflictException("Un almacén inactivo no puede ser el principal.");

            var current = await _warehouseRepository.GetDefaultAsync(companyId, ct);

            if (current is not null && current.Id != warehouse.Id)
                current.RemoveDefault();

            warehouse.SetAsDefault();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(warehouse);
        }

        public async Task<WarehouseResponse> ActivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var warehouse = await FindAsync(id, companyId, ct);

            warehouse.Activate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(warehouse);
        }

        public async Task<WarehouseResponse> DeactivateAsync(long id, long companyId, CancellationToken ct = default)
        {
            var warehouse = await FindAsync(id, companyId, ct);

            if (warehouse.IsDefault)
                throw new ConflictException("No se puede desactivar el almacén principal.");

            warehouse.Deactivate();
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(warehouse);
        }

        private async Task<Warehouse> FindAsync(long id, long companyId, CancellationToken ct) =>
            await _warehouseRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El almacén con ID {id} no fue encontrado.");

        private async Task EnsureUniqueNameAsync(long companyId, string name, long? excludeId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio.");

            if (await _warehouseRepository.ExistsNameAsync(companyId, name.Trim(), excludeId, ct))
                throw new ConflictException("Ya existe un almacén con ese nombre.");
        }

        private static WarehouseResponse MapToResponse(Warehouse w) =>
            new(w.Id, w.Name, w.Address, w.IsDefault, w.IsActive);
    }
}