using System.Linq;
using System.Windows;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS;

public partial class AddingWindow : Window
{
    public AddingWindow()
    {
        InitializeComponent();
        LoadRoles();
    }

    private void LoadRoles()
    {
        using var context = new ServiceCenterContext();
        RoleBox.ItemsSource = context.Roles.OrderBy(r => r.RoleId).ToList();
        RoleBox.DisplayMemberPath = "RoleName";
        RoleBox.SelectedValuePath = "RoleId";
        RoleBox.SelectedIndex = 2;
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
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
        if (context.Authorizations.Any(a => a.Login == login))
        {
            ErrorTextBlock.Text = "Пользователь с таким логином уже существует.";
            return;
        }

        var authorization = new Authorization { Login = login, Password = password };
        var user = new User
        {
            LastName = lastName,
            FirstName = firstName,
            MiddleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName,
            Phone = phone,
            Email = email,
            RoleId = (int)RoleBox.SelectedValue,
            IsBlocked = false,
            Authorization = authorization
        };

        context.Users.Add(user);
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
