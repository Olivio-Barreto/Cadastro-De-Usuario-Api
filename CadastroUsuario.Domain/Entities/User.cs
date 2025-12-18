using CadastroUsuario.Domain.Entities.Abstractions;
using CadastroUsuario.Domain.Entities.enums;

namespace CadastroUsuario.Domain.Entities;

public class User : BaseEntity
{
#nullable disable
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public RoleTypes Role { get; private set; }
    private string _errorMessage;
#nullable enable

    public User()
    {
        Id = Guid.NewGuid();
    }

    public User(string name, string email, string password) : this()
    {
        Name = name;
        Email = email;
        Password = password;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            _errorMessage = "Name cannot be null or contain whitespace.";
            throw new ArgumentNullException(nameof(name));
        }

        if (name.Length < 3)
        {
            _errorMessage = "Name must be at least 3 characters long.";
            throw new ArgumentOutOfRangeException(nameof(name), _errorMessage);
        }

        Name = name;
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            _errorMessage = "Email cannot be null or contain whitespace.";
            throw new ArgumentNullException(nameof(email), _errorMessage);
        }

        Email = email;
    }

    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            _errorMessage = "Password cannot be null or contain whitespace.";
            throw new ArgumentNullException(nameof(password), _errorMessage);
        }

        Password = password;
    }

    public void SetRole(RoleTypes role)
    {
        Role = role;
    }
}