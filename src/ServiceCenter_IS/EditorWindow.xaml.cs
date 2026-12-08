using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS;

public partial class EditorWindow : Window
{
    private readonly int _userId;

    public EditorWindow(int userId)
    {
        InitializeComponent();
        _userId = userId;
        LoadRoles();
        LoadUserData();
    }

    private void LoadRoles()
    {
        using var context = new ServiceCenterContext();
        RoleBox.ItemsSource = context.Roles.OrderBy(r => r.RoleId).ToList();
        RoleBox.DisplayMemberPath = "RoleName";
        RoleBox.SelectedValuePath = "RoleId";
    }

    private void LoadUserData()
    {
        using var context = new ServiceCenterContext();
        var user = context.Users
            .Include(u => u.Authorization)
            .First(u => u.UserId == _userId);

        LastNameBox.Text = user.LastName;
        FirstNameBox.Text = user.FirstName;
        MiddleNameBox.Text = user.MiddleName ?? "";
        PhoneBox.Text = user.Phone;
        EmailBox.Text = user.Email;
        RoleBox.SelectedValue = user.RoleId;
        LoginBox.Text = user.Authorization.Login;
        PasswordBox.Password = user.Authorization.Password;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorTextBlock.Text = "";
        var lastName = LastNameBox.Text.Trim();
        var firstName = FirstNameBox.Text.Trim();
        var middleName = MiddleNameBox.Text.Trim();
        var phone = PhoneBox.Text.Trim();
        var email = EmailBox.Text.Trim();
        var login = LoginBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) ||
            RoleBox.SelectedValue is null)
        {
            ErrorTextBlock.Text = "Заполните все обязательные поля.";
            return;
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            ErrorTextBlock.Text = "Введите корректный адрес электронной почты.";
            return;
        }

        using var context = new ServiceCenterContext();
        var user = context.Users
            .Include(u => u.Authorization)
            .First(u => u.UserId == _userId);

        if (context.Authorizations.Any(a => a.Login == login && a.AuthorizationId != user.AuthorizationId))
        {
            ErrorTextBlock.Text = "Пользователь с таким логином уже существует.";
            return;
        }

        user.LastName = lastName;
        user.FirstName = firstName;
        user.MiddleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName;
        user.Phone = phone;
        user.Email = email;
        user.RoleId = (int)RoleBox.SelectedValue;
        user.Authorization.Login = login;
        user.Authorization.Password = password;
        context.SaveChanges();

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
