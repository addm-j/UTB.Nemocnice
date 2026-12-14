namespace UTB.Nemocnice.Domain.Interfaces
{
    public interface IUser
    {
        int Id { get; set; }
        string? UserName { get; set; }
        string? Email { get; set; }
        string? PhoneNumber { get; set; }
        string? FirstName { get; set; }
        string? LastName { get; set; }
    }
}
