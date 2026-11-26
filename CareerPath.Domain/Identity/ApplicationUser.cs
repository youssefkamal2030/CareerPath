using Microsoft.AspNetCore.Identity;
using System;

namespace CareerPath.Domain.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string password { get; set; } = string.Empty;
        public string? ProfileID { get; set; }
        public DateTime CreatedAt { get; private set; }
        public virtual UserProfile? Profile { get; private set; }
        public string Role { get; set; } = "User";
        private ApplicationUser() { }

        public ApplicationUser(string email, string password, string username = null) : base(email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format.", nameof(email));

            UserName = !string.IsNullOrWhiteSpace(username) ? username : email;
            Email = email;
            CreatedAt = DateTime.UtcNow;
            this.password = password;
            ProfileID = string.Empty;
        }

        public void SetProfile(UserProfile profile)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile), "Profile cannot be null.");
            ProfileID = profile.Id;
        }
        public void SetId(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            Id = id.ToString();
        }
    }
}