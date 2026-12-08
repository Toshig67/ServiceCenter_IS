using System.Windows;
using ServiceCenter_IS.DataBase;
using ServiceCenter_IS.Pages;

namespace ServiceCenter_IS;

public partial class MainMenuWindow : Window
{
    private readonly User _user;

    public MainMenuWindow(User user)
    {
        InitializeComponent();
        _user = user;

        UserNameTextBlock.Text = $"{user.LastName} {user.FirstName}";
        RoleTextBlock.Text = user.Role.RoleName;
        AvatarTextBlock.Text = user.LastName[..1].ToUpper();

        var isAdmin = user.Role.RoleName == "Администратор";
        var isClient = user.Role.RoleName == "Клиент";
        AdminNavButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        UserNavButton.Visibility = isClient ? Visibility.Visible : Visibility.Collapsed;

        MainFrame.Navigate(new DashboardPage());
    }

    private void DashboardButton_Click(object sender, RoutedEventArgs e)
        => MainFrame.Navigate(new DashboardPage());

    private void AdminButton_Click(object sender, RoutedEventArgs e)
        => MainFrame.Navigate(new AdminPage(_user));

    private void UserButton_Click(object sender, RoutedEventArgs e)
        => MainFrame.Navigate(new UserPage(_user));

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new MainWindow();
        loginWindow.Show();
        Close();
    }
}
