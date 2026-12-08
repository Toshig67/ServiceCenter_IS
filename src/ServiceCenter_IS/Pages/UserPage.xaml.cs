using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using ServiceCenter_IS.DataBase;

namespace ServiceCenter_IS.Pages;

public partial class UserPage : Page
{
    private readonly User _user;

    public UserPage(User user)
    {
        InitializeComponent();
        _user = user;
        LoadServices();
        LoadOrders();
        DateBox.SelectedDate = DateTime.Today;
    }

    private void LoadServices()
    {
        using var context = new ServiceCenterContext();
        var services = context.Services
            .Include(s => s.Discount)
            .OrderBy(s => s.ServiceId)
            .ToList();

        ServicesList.ItemsSource = services.Select(s => new ServiceRow
        {
            ServiceId = s.ServiceId,
            Name = s.Name,
            Description = s.Description,
            PriceText = $"{s.Price:N2} ₽",
            DiscountText = s.Discount is null
                ? "Без скидки"
                : $"{s.Discount.DiscountName}: −{s.Discount.DiscountPercent} %"
        }).ToList();

        ServiceBox.ItemsSource = services;
        ServiceBox.DisplayMemberPath = "Name";
        ServiceBox.SelectedValuePath = "ServiceId";
        if (services.Count > 0)
            ServiceBox.SelectedIndex = 0;
    }

    private void LoadOrders()
    {
        using var context = new ServiceCenterContext();
        OrdersGrid.ItemsSource = context.Orders
            .Include(o => o.Service)
            .Include(o => o.Status)
            .Where(o => o.ClientId == _user.UserId)
            .OrderByDescending(o => o.OrderId)
            .ToList()
            .Select(o => new
            {
                Service = o.Service.Name,
                Date = o.AppointmentDate.ToString("dd.MM.yyyy"),
                Time = o.AppointmentTime.ToString("HH:mm"),
                Quantity = o.Quantity,
                Cost = o.Cost,
                Status = o.Status.StatusName
            })
            .ToList();
    }

    private Service? SelectedService => ServiceBox.SelectedItem as Service;

    private void ServicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ServicesList.SelectedItem is ServiceRow row)
            ServiceBox.SelectedValue = row.ServiceId;
    }

    private void ServiceBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => UpdateTotal();

    private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
        => UpdateTotal();

    private void UpdateTotal()
    {
        if (TotalTextBlock is null || QuantityBox is null)
            return;

        var service = SelectedService;
        if (service is null || !int.TryParse(QuantityBox.Text, out var quantity) || quantity <= 0)
        {
            TotalTextBlock.Text = "Стоимость: 0,00 ₽";
            return;
        }

        var cost = service.Price * quantity;
        if (service.Discount is not null)
            cost -= cost * service.Discount.DiscountPercent / 100m;
        TotalTextBlock.Text = $"Стоимость: {cost:N2} ₽";
    }

    private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorTextBlock.Text = "";
        var service = SelectedService;
        if (service is null || DateBox.SelectedDate is null ||
            !TimeOnly.TryParse(TimeBox.Text, out var time) ||
            !int.TryParse(QuantityBox.Text, out var quantity) || quantity <= 0)
        {
            ErrorTextBlock.Text = "Выберите услугу, дату, время и корректное количество.";
            return;
        }

        using var context = new ServiceCenterContext();
        var statusId = context.Statuses
            .Where(s => s.StatusName == "Принята")
            .Select(s => s.StatusId)
            .First();

        var cost = service.Price * quantity;
        if (service.Discount is not null)
            cost -= cost * service.Discount.DiscountPercent / 100m;

        var order = new Order
        {
            ClientId = _user.UserId,
            ServiceId = service.ServiceId,
            StatusId = statusId,
            AppointmentDate = DateOnly.FromDateTime(DateBox.SelectedDate.Value),
            AppointmentTime = time,
            Quantity = quantity,
            Cost = cost
        };
        context.Orders.Add(order);
        context.SaveChanges();

        LoadOrders();
        ErrorTextBlock.Text = "Заявка успешно оформлена.";
        ErrorTextBlock.Foreground = (System.Windows.Media.Brush)FindResource("SuccessBrush");
    }
}

public class ServiceRow
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string PriceText { get; set; } = "";
    public string DiscountText { get; set; } = "";
}
