using System;

namespace ECommerce.Application.Auth;

public record AppUser(int Id, string Email, string Password, string FullName, DateOnly BirthDate, string[] Roles);

public record AppRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

public class InMemoryUserService
{

    private List<AppUser> users = new();
    public InMemoryUserService()
    {
        users.AddRange(
            new AppUser(1, "admin@local.shop", "Pass!123", "Yönetici", new DateOnly(1980,7,1), [AppRoles.Admin]),
            new AppUser(2, "user1@local.shop", "Pass!123", "Serkan Keskin", new DateOnly(1990,7,1), [AppRoles.Customer]),
            new AppUser(3, "user2@local.shop", "Pass!123", "Cansu Dere", new DateOnly(2010,7,1), [AppRoles.Customer])
        );
    }

    public AppUser? ValidateUser(string email, string password)
    {
        return users.FirstOrDefault(u=>u.Email == email && u.Password == password);

    }

    public AppUser AddUser(string email, string password, string fullName, DateOnly birthDate, string role )
    {
        var id = users.Max(u=>u.Id) + 1;
        var user = new AppUser(id,email,password,fullName,birthDate,[role]);
        users.Add(user);
        return user;

    }
}
