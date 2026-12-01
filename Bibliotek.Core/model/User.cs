using System.ComponentModel.DataAnnotations;

public class User
{
    public Guid userId {get; set;}
    public string Username {get; set;} = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string password {get; set;} = string.Empty;

    public enum Role
    {
        Librarian,
        Customer
    }
    public Role UserRole {get; private set;}
}