using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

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

        LoadData();
    }

    /// <summary>Загружает данные из БД для отображения на главном окне.</summary>
    private void LoadData()
    {
        using var context = new ServiceCenterContext();

        ServicesGrid.ItemsSource = context.Services
            .Include(s => s.Discount)
            .OrderBy(s => s.ServiceId)
            .Take(5)
            .ToList();
        ServicesCountTextBlock.Text = context.Services.Count().ToString();
        OrdersCountTextBlock.Text = context.Orders.Count().ToString();
        PartsCountTextBlock.Text = context.Parts.Count().ToString();

        var clientRoleId = context.Roles
            .Where(r => r.RoleName == "Клиент")
            .Select(r => r.RoleId)
            .First();
        ClientsCountTextBlock.Text = context.Users.Count(u => u.RoleId == clientRoleId).ToString();

        var orders = context.Orders
            .Include(o => o.Client)
            .Include(o => o.Service)
            .Include(o => o.Status)
            .OrderByDescending(o => o.OrderId)
            .Take(5)
            .ToList()
            .Select(o => new
            {
                Client = $"{o.Client.LastName} {o.Client.FirstName}",
                Service = o.Service.Name,
                Status = o.Status.StatusName,
                Date = o.AppointmentDate.ToString("dd.MM.yyyy"),
                Cost = o.Cost
            })
            .ToList();

        OrdersGrid.ItemsSource = orders;
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new MainWindow();
        loginWindow.Show();
        Close();
    }
}
