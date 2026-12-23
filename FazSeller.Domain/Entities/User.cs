using FazSeller.Domain.Common;
using FazSeller.Domain.Enums;

namespace FazSeller.Domain.Entities
{
    public class User : EntityBase
    {
        public long CompanyId { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public DateTime? LastLoginAt { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; } = true;
        public Company Company { get; private set; } = null!;

        private User() { }

        private User(string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public void ChangeRole(UserRole role)
        {
            if (!Enum.IsDefined(role) || role is UserRole.Owner or UserRole.PlatformAdmin)
                throw new ArgumentException("Ese rol no se puede asignar.");

            if (Role is UserRole.Owner or UserRole.PlatformAdmin)
                throw new InvalidOperationException("El rol de este usuario no se puede cambiar.");

            Role = role;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Registration: creates the Owner together with a company that has not been saved yet.
        /// EF fills in CompanyId on SaveChanges.
        /// </summary>
        public static User CreateOwner(Company company, string firstName, string lastName, string email, string passwordHash)
        {
            if (company is null)
                throw new ArgumentException("La empresa es obligatoria.");

            var user = Build(firstName, lastName, email, passwordHash, UserRole.Owner);
            user.Company = company;
            return user;
        }

        /// <summary>
        /// Adds a member to an existing company (invitations, etc.).
        /// </summary>
        public static User Create(long companyId, string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            if (companyId <= 0)
                throw new ArgumentException("El CompanyId es inválido.");

            if (role == UserRole.PlatformAdmin)
                throw new ArgumentException("No se puede crear un usuario de plataforma desde este flujo.");

            var user = Build(firstName, lastName, email, passwordHash, role);
            user.CompanyId = companyId;
            return user;
        }

        public void UpdateProfile(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("El apellido es obligatorio.");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangePassword(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("La contraseña es obligatoria.");

            PasswordHash = passwordHash;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateLastLogin()
        {
            LastLoginAt = DateTime.UtcNow;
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

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static User Build(string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("El email no es válido.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("La contraseña es obligatoria.");

            return new User(firstName.Trim(), lastName.Trim(), NormalizeEmail(email), passwordHash, role);
        }
    }
}