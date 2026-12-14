using UTB.Nemocnice.Domain.Entities.Interfaces;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Application.Records
{
    internal record UserRecord : IUser
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}