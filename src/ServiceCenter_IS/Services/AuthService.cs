using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS.Services;

/// <summary>
/// Сервис авторизации: поиск пользователя, проверка пароля,
/// блокировка учётной записи и получение сведений о текущем пользователе.
/// </summary>
public class AuthService
{
    /// <summary>Максимальное количество неудачных попыток входа.</summary>
    public const int MaxAttempts = 3;

    /// <summary>Находит пользователя по логину вместе с ролью и учётными данными.</summary>
    public User? FindUser(string login)
    {
        using var context = new ServiceCenterContext();
        return context.Users
            .Include(u => u.Role)
            .Include(u => u.Authorization)
            .FirstOrDefault(u => u.Authorization.Login == login);
    }

    /// <summary>Проверяет пароль пользователя.</summary>
    public bool CheckPassword(User user, string password)
        => string.Equals(user.Authorization.Password, password, StringComparison.Ordinal);

    /// <summary>Блокирует учётную запись после исчерпания попыток входа.</summary>
    public void BlockUser(int userId)
    {
        using var context = new ServiceCenterContext();
        var user = context.Users.Find(userId);
        if (user is { IsBlocked: false })
        {
            user.IsBlocked = true;
            context.SaveChanges();
        }
    }

    /// <summary>Проверяет, является ли пользователь администратором.</summary>
    public bool IsAdmin(User user) => user.Role.RoleName == "Администратор";

    /// <summary>Возвращает ФИО пользователя.</summary>
    public string GetCurrentUserFullName(User user)
        => $"{user.LastName} {user.FirstName} {user.MiddleName}".Trim();

    /// <summary>Возвращает название роли пользователя.</summary>
    public string GetRoleName(User user) => user.Role.RoleName;
}
