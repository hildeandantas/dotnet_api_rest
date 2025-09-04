public class UserModel
{
    public UserModel(string name, string surName, string email, string password, bool isAdmin)
    {
        Id = Guid.NewGuid();
        Name = name;
        SurName = surName;
        Email = email;
        Password = password;
        IsAdmin = isAdmin;
    }

    public Guid Id { get; init; }
    public string Name { get; private set; }
    public string SurName { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public bool IsAdmin { get; private set; }
}