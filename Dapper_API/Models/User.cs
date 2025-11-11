namespace Dapper_API.Models;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime? UpdateDate { get; set; }
    public DateTime CreationDate { get; set; }
    public bool IsActive { get; set; }
}
