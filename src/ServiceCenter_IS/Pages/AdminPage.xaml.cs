using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS.Pages;

public partial class AdminPage : Page
{
    private readonly User _admin;
    private UserRow? _selected;

    public AdminPage(User admin)
    {
        InitializeComponent();
        _admin = admin;
        LoadUsers();
    }

    private void LoadUsers()
    {
        using var context = new ServiceCenterContext();
        var rows = context.Users
            .Include(u => u.Role)
            .Include(u => u.Authorization)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToList()
            .Select(u => new UserRow
            {
                UserId = u.UserId,
                FullName = $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim(),
                RoleName = u.Role.RoleName,
                Login = u.Authorization.Login,
                IsBlocked = u.IsBlocked,
                Status = u.IsBlocked ? "Заблокирован" : "Активен",
                StatusBackground = u.IsBlocked
                    ? new SolidColorBrush(Color.FromRgb(255, 235, 238))
                    : new SolidColorBrush(Color.FromRgb(232, 245, 233)),
                StatusForeground = u.IsBlocked
                    ? new SolidColorBrush(Color.FromRgb(198, 40, 40))
                    : new SolidColorBrush(Color.FromRgb(46, 125, 50))
            })
            .ToList();
        UsersList.ItemsSource = rows;
        _selected = null;
    }

    private void UsersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => _selected = UsersList.SelectedItem as UserRow;

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AddingWindow { Owner = Window.GetWindow(this) };
        if (window.ShowDialog() == true)
            LoadUsers();
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null)
        {
            MessageBox.Show("Выберите пользователя в списке.", "Редактирование",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var window = new EditorWindow(_selected.UserId) { Owner = Window.GetWindow(this) };
        if (window.ShowDialog() == true)
            LoadUsers();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null)
        {
            MessageBox.Show("Выберите пользователя в списке.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show($"Удалить пользователя «{_selected.FullName}»?", "Удаление",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            using var context = new ServiceCenterContext();
            var user = context.Users
                .Include(u => u.Authorization)
                .First(u => u.UserId == _selected.UserId);
            var auth = user.Authorization;
            context.Users.Remove(user);
            context.Authorizations.Remove(auth);
            context.SaveChanges();
            LoadUsers();
        }
        catch
        {
            MessageBox.Show("Нельзя удалить пользователя, у которого есть заявки или сообщения.",
                "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BlockButton_Click(object sender, RoutedEventArgs e) => SetBlocked(true);

    private void UnblockButton_Click(object sender, RoutedEventArgs e) => SetBlocked(false);

    private void SetBlocked(bool blocked)
    {
        if (_selected is null)
        {
            MessageBox.Show("Выберите пользователя в списке.", "Блокировка",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        using var context = new ServiceCenterContext();
        var user = context.Users.Find(_selected.UserId);
        if (user is null)
            return;
        user.IsBlocked = blocked;
        context.SaveChanges();
        LoadUsers();
    }
}

public class UserRow
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string RoleName { get; set; } = "";
    public string Login { get; set; } = "";
    public bool IsBlocked { get; set; }
    public string Status { get; set; } = "";
    public Brush StatusBackground { get; set; } = Brushes.Transparent;
    public Brush StatusForeground { get; set; } = Brushes.Black;
}
