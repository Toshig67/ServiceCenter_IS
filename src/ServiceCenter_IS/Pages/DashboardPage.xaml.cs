using System.Linq;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS.Pages;

public partial class DashboardPage : Page
{
    public DashboardPage()
    {
        InitializeComponent();
        LoadData();
    }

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

        OrdersGrid.ItemsSource = context.Orders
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
    }
}
