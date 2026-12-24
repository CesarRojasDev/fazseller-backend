namespace FazSeller.Domain.Common
{
    public class AuditableEntity : EntityBase
    {
        public long CreatedByUserId { get; private set; }
        public long? UpdatedByUserId { get; private set; }
    }
}