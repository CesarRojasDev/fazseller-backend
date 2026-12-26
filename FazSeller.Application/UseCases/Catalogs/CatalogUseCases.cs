using FazSeller.Application.DTOs;
using FazSeller.Application.Exceptions;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Domain.Entities;
using FazSeller.Domain.Enums;

namespace FazSeller.Application.UseCases.Catalogs
{
    public class CatalogUseCases : ICatalogUseCases
    {
        private const int MaxGenerationsShown = 50;

        // Mayor que el tiempo de espera del servicio PDF
        private static readonly TimeSpan GenerationTimeout = TimeSpan.FromMinutes(10);

        private readonly ICatalogRepository _catalogRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly ICatalogPdfClient _pdfClient;
        private readonly IUnitOfWork _unitOfWork;

        public CatalogUseCases(
            ICatalogRepository catalogRepository,
            ISubscriptionRepository subscriptionRepository,
            ICatalogPdfClient pdfClient,
            IUnitOfWork unitOfWork)
        {
            _catalogRepository = catalogRepository;
            _subscriptionRepository = subscriptionRepository;
            _pdfClient = pdfClient;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CatalogTemplateResponse>> GetTemplatesAsync(long companyId, CancellationToken ct = default)
        {
            var plan = (await FindSubscriptionAsync(companyId, ct)).Plan;

            return CatalogTemplate.All
                .Select(t => new CatalogTemplateResponse(
                    t.Code, t.Name, t.Description, t.RequiredTier, t.IsAvailableFor(plan)))
                .ToList();
        }

        public async Task<CatalogUsageResponse> GetUsageAsync(long companyId, CancellationToken ct = default)
        {
            var subscription = await FindSubscriptionAsync(companyId, ct);
            var plan = subscription.Plan;

            return new CatalogUsageResponse(
                await CountThisMonthAsync(subscription.Company, ct),
                plan.MaxCatalogsPerMonth,
                MaxProducts(plan),
                CanCustomizeColors(plan),
                CanCustomizeCover(plan),
                CanRemoveBranding(plan));
        }

        public async Task<List<CatalogResponse>> GetAllAsync(long companyId, CancellationToken ct = default) =>
            (await _catalogRepository.GetAllAsync(companyId, ct)).Select(MapToResponse).ToList();

        public async Task<CatalogResponse> GetByIdAsync(long id, long companyId, CancellationToken ct = default) =>
            MapToResponse(await FindCatalogAsync(id, companyId, ct));

        public async Task<List<CatalogGenerationResponse>> GetGenerationsAsync(
            long id, long companyId, CancellationToken ct = default)
        {
            await FindCatalogAsync(id, companyId, ct);

            return (await _catalogRepository.GetGenerationsAsync(companyId, id, MaxGenerationsShown, ct))
                .Select(g => new CatalogGenerationResponse(
                    g.Id, g.TemplateCode, g.ProductCount, g.Status, g.CreatedAt, g.FinishedAt, g.Error))
                .ToList();
        }

        public async Task<CatalogResponse> CreateAsync(
            long companyId, SaveCatalogRequest request, CancellationToken ct = default)
        {
            var catalog = Catalog.Create(companyId, ToSpecification(request));
            await EnsureCanSaveAsync(catalog, null, ct);

            _catalogRepository.Add(catalog);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(catalog);
        }

        public async Task<CatalogResponse> UpdateAsync(
            long id, long companyId, SaveCatalogRequest request, CancellationToken ct = default)
        {
            var catalog = await FindCatalogAsync(id, companyId, ct);

            catalog.Configure(ToSpecification(request));
            await EnsureCanSaveAsync(catalog, id, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(catalog);
        }

        public async Task DeleteAsync(long id, long companyId, CancellationToken ct = default)
        {
            _catalogRepository.Remove(await FindCatalogAsync(id, companyId, ct));
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<CatalogFileResponse> GenerateAsync(
            long id, long companyId, long userId, CancellationToken ct = default)
        {
            var catalog = await FindCatalogAsync(id, companyId, ct);
            var subscription = await FindSubscriptionAsync(companyId, ct);
            var plan = subscription.Plan;

            // El plan pudo cambiar desde que se guardó el catálogo
            EnsureTemplateAllowed(catalog, plan);

            var maxProducts = MaxProducts(plan);
            var products = await _catalogRepository.GetProductsAsync(catalog, maxProducts + 1, ct);

            if (products.Count == 0)
                throw new ConflictException("El catálogo no tiene productos activos para mostrar.");
            if (products.Count > maxProducts)
                throw new ConflictException(
                    $"El catálogo supera el límite de {maxProducts} producto(s). Elige menos productos o categorías.");

            var generation = CatalogGeneration.Start(catalog, products.Count, userId);
            await ReserveAsync(generation, subscription, ct);

            try
            {
                var pdf = await _pdfClient.GenerateAsync(ToDocument(catalog, subscription, products), ct);

                generation.Complete();
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return new CatalogFileResponse(pdf, $"{catalog.Name}.pdf");
            }
            catch (Exception ex) when (generation.Status == CatalogGenerationStatus.InProgress)
            {
                // Una generación fallida no cuenta para el límite del plan
                generation.Fail(ex is ServiceUnavailableException
                    ? ex.Message
                    : "La generación se interrumpió.");
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
                throw;
            }
        }

        private Task ReserveAsync(CatalogGeneration generation, Subscription subscription, CancellationToken ct) =>
            _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _catalogRepository.LockGenerationsAsync(subscription.CompanyId, ct);

                if (await CountThisMonthAsync(subscription.Company, ct) >= subscription.Plan.MaxCatalogsPerMonth)
                    throw new ConflictException(
                        $"Alcanzaste el límite de {subscription.Plan.MaxCatalogsPerMonth} catálogo(s) al mes de tu plan " +
                        $"'{subscription.Plan.Name}'. Actualiza tu plan para generar más.");

                _catalogRepository.AddGeneration(generation);
                await _unitOfWork.SaveChangesAsync(ct);
            }, ct);

        private Task<int> CountThisMonthAsync(Company company, CancellationToken ct) =>
            _catalogRepository.CountGenerationsAsync(
                company.Id, StartOfMonthUtc(company.TimeZone), DateTime.UtcNow - GenerationTimeout, ct);

        // El mes empieza a medianoche en la zona horaria de la empresa
        private static DateTime StartOfMonthUtc(string timeZone)
        {
            if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out var zone))
                zone = TimeZoneInfo.Utc;

            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
            var start = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            return DateTime.SpecifyKind(start - zone.GetUtcOffset(start), DateTimeKind.Utc);
        }

        private async Task EnsureCanSaveAsync(Catalog catalog, long? excludeId, CancellationToken ct)
        {
            var plan = (await FindSubscriptionAsync(catalog.CompanyId, ct)).Plan;

            EnsureTemplateAllowed(catalog, plan);
            if (catalog.HasCustomColors && !CanCustomizeColors(plan))
                throw new ForbiddenException($"Tu plan '{plan.Name}' no incluye colores personalizados.");
            if (catalog.BackgroundImageUrl is not null && !CanCustomizeCover(plan))
                throw new ForbiddenException($"Tu plan '{plan.Name}' no incluye imagen de portada.");

            if (await _catalogRepository.ExistsNameAsync(catalog.CompanyId, catalog.Name, excludeId, ct))
                throw new ConflictException($"Ya existe un catálogo con el nombre '{catalog.Name}'.");

            var categoryIds = catalog.Categories.Select(c => c.CategoryId).ToList();
            if (await _catalogRepository.CountCategoriesAsync(catalog.CompanyId, categoryIds, ct) != categoryIds.Count)
                throw new NotFoundException("Una de las categorías elegidas no fue encontrada.");

            var productIds = catalog.Products.Select(p => p.ProductId).ToList();
            if (await _catalogRepository.CountProductsAsync(catalog.CompanyId, productIds, ct) != productIds.Count)
                throw new NotFoundException("Uno de los productos elegidos no fue encontrado.");
        }

        private static void EnsureTemplateAllowed(Catalog catalog, Plan plan)
        {
            var template = CatalogTemplate.Find(catalog.TemplateCode)
                ?? throw new ConflictException("La plantilla de este catálogo ya no está disponible. Elige otra.");

            if (!template.IsAvailableFor(plan))
                throw new ForbiddenException(
                    $"Tu plan '{plan.Name}' no incluye la plantilla '{template.Name}'. Actualiza tu plan o elige otra.");
        }

        private static int MaxProducts(Plan plan) =>
            Math.Min(plan.MaxProductsPerCatalog ?? Catalog.MaxProducts, Catalog.MaxProducts);

        private static bool CanCustomizeColors(Plan plan) => plan.Customization >= FeatureTier.Basic;
        private static bool CanCustomizeCover(Plan plan) => plan.Customization >= FeatureTier.Standard;
        private static bool CanRemoveBranding(Plan plan) => plan.Customization >= FeatureTier.Full;

        private async Task<Catalog> FindCatalogAsync(long id, long companyId, CancellationToken ct) =>
            await _catalogRepository.GetByIdAsync(id, companyId, ct)
                ?? throw new NotFoundException($"El catálogo con ID {id} no fue encontrado.");

        private async Task<Subscription> FindSubscriptionAsync(long companyId, CancellationToken ct) =>
            await _subscriptionRepository.GetActiveByCompanyIdAsync(companyId, ct)
                ?? throw new ConflictException("No tienes una suscripción activa.");

        // Lo que el plan actual ya no incluye se omite, aunque siga guardado en el catálogo
        private static CatalogPdfDocument ToDocument(Catalog c, Subscription subscription, List<Product> products)
        {
            var plan = subscription.Plan;
            var colors = CanCustomizeColors(plan);

            // Si el usuario eligió los productos uno a uno, se respeta su orden y no hay secciones
            var byCategory = c.Selection != CatalogSelection.Products;

            return new CatalogPdfDocument(
                c.TemplateCode,
                c.Title,
                c.Subtitle,
                subscription.Company.Name,
                WebUrlOrNull(subscription.Company.LogoUrl),
                c.ContactPhone,
                c.ContactEmail,
                c.Website,
                colors ? c.PrimaryColor : null,
                colors ? c.SecondaryColor : null,
                colors ? c.AccentColor : null,
                CanCustomizeCover(plan) ? c.BackgroundImageUrl : null,
                subscription.Company.Currency.ToString(),
                c.ShowPrices,
                !CanRemoveBranding(plan),
                products.Select(p => new CatalogPdfProduct(
                    string.IsNullOrWhiteSpace(p.Name) ? p.Sku : p.Name,
                    c.ShowDescription ? p.Description : null,
                    c.ShowPrices ? p.Price : null,
                    c.ShowSku ? p.Sku : null,
                    byCategory ? p.Category.Name : null,
                    WebUrlOrNull(p.ImageUrl))).ToList());
        }

        private static string? WebUrlOrNull(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
                ? uri.AbsoluteUri
                : null;

        private static CatalogSpecification ToSpecification(SaveCatalogRequest r) => new()
        {
            Name = r.Name,
            TemplateCode = r.TemplateCode,
            Title = r.Title,
            Subtitle = r.Subtitle,
            ContactPhone = r.ContactPhone,
            ContactEmail = r.ContactEmail,
            Website = r.Website,
            ShowPrices = r.ShowPrices,
            ShowSku = r.ShowSku,
            ShowDescription = r.ShowDescription,
            PrimaryColor = r.PrimaryColor,
            SecondaryColor = r.SecondaryColor,
            AccentColor = r.AccentColor,
            BackgroundImageUrl = r.BackgroundImageUrl,
            Selection = r.Selection,
            OnlyInStock = r.OnlyInStock,
            CategoryIds = r.CategoryIds ?? [],
            ProductIds = r.ProductIds ?? []
        };

        private static CatalogResponse MapToResponse(Catalog c) => new(
            c.Id, c.Name, c.TemplateCode, c.Title, c.Subtitle, c.ContactPhone, c.ContactEmail, c.Website,
            c.ShowPrices, c.ShowSku, c.ShowDescription,
            c.PrimaryColor, c.SecondaryColor, c.AccentColor, c.BackgroundImageUrl,
            c.Selection, c.OnlyInStock,
            c.Categories.Select(x => x.CategoryId).ToList(),
            c.Products.OrderBy(x => x.Position).Select(x => x.ProductId).ToList(),
            c.CreatedAt, c.UpdatedAt);
    }
}
