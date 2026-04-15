using Microsoft.AspNetCore.Identity;
using System.Data;

namespace user_service.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Document { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public bool IsActive { get; private set; }

        protected User() { }

        public User(string name, string email, string document,string passwordHash, string phoneNumber, string role)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Document = document;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            Role = role;            
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        public void Update(string name, string email, string phoneNumber)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void ChangePassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }

    }
}
