
using FazSeller.Domain.Common;

namespace FazSeller.Domain.Entities
{
    public class Platform : EntityBase
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public bool IsActive { get; private set; } = true;
        public ICollection<PlatformAccount> Accounts { get; private set; } = new List<PlatformAccount>();

        private Platform() { }

        private Platform(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public static Platform Create(string code, string name)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code is required.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            return new Platform(code.ToUpper().Trim(), name.Trim());
        }

        public void Update(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}