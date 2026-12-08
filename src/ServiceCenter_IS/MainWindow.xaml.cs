using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using ServiceCenter_IS.DataBase;
using ServiceCenter_IS.Services;

namespace ServiceCenter_IS;

public partial class MainWindow : Window
{
    private readonly AuthService _authService = new();
    private string _currentCaptcha = string.Empty;
    private int _failedAttempts;

    public MainWindow()
    {
        InitializeComponent();
        GenerateCaptcha();
        LoadDatabaseStatus();
    }

    /// <summary>Проверка подключения к БД и вывод количества записей (ПР №1.4).</summary>
    private void LoadDatabaseStatus()
    {
        try
        {
            using var context = new ServiceCenterContext();
            var servicesCount = context.Services.Count();
            var ordersCount = context.Orders.Count();

            DbStatusTextBlock.Text = $"Подключение к БД установлено · услуг: {servicesCount} · заявок: {ordersCount}";
            DbStatusDot.Fill = (Brush)FindResource("SuccessBrush");
        }
        catch (Exception ex)
        {
            DbStatusTextBlock.Text = "Нет подключения к базе данных";
            DbStatusDot.Fill = (Brush)FindResource("ErrorBrush");
            DbStatusTextBlock.ToolTip = ex.Message;
        }
    }

    /// <summary>Генерирует новый проверочный код (капчу).</summary>
    private void GenerateCaptcha()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var random = new Random();
        _currentCaptcha = new string(Enumerable.Repeat(chars, 4)
            .Select(s => s[random.Next(s.Length)]).ToArray());

        CaptchaTextBlock.Text = string.Join("  ", _currentCaptcha);
        CaptchaTextBox.Clear();
    }

    private void RefreshCaptcha_Click(object sender, RoutedEventArgs e) => GenerateCaptcha();

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        HideError();

        var login = LoginTextBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ShowError("Введите логин и пароль.");
            return;
        }

        if (string.IsNullOrWhiteSpace(CaptchaTextBox.Text) ||
            !CaptchaTextBox.Text.Trim().Equals(_currentCaptcha, StringComparison.OrdinalIgnoreCase))
        {
            ShowError("Неверно введён проверочный код.");
            GenerateCaptcha();
            CaptchaTextBox.Focus();
            return;
        }

        try
        {
            var user = _authService.FindUser(login);
            if (user is null)
            {
                RegisterFailedAttempt("Неверный логин или пароль.");
                return;
            }

            if (user.IsBlocked)
            {
                ShowBlocked();
                return;
            }

            if (!_authService.CheckPassword(user, password))
            {
                RegisterFailedAttempt("Неверный логин или пароль.", user);
                return;
            }

            _failedAttempts = 0;
            var menu = new MainMenuWindow(user);
            menu.Show();
            Close();
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка подключения к базе данных: {ex.Message}");
        }
    }

    /// <summary>Учитывает неудачную попытку и блокирует пользователя после третьей.</summary>
    private void RegisterFailedAttempt(string message, User? user = null)
    {
        _failedAttempts++;
        var remaining = Math.Max(AuthService.MaxAttempts - _failedAttempts, 0);

        if (user is not null && _failedAttempts >= AuthService.MaxAttempts)
        {
            _authService.BlockUser(user.UserId);
            ShowBlocked();
            return;
        }

        ShowError($"{message} Осталось попыток: {remaining}.");
        PasswordBox.Clear();
        GenerateCaptcha();
        LoginTextBox.Focus();
    }

    private void ShowBlocked()
    {
        ShowError("Учётная запись заблокирована. Обратитесь к администратору.");
        LoginButton.IsEnabled = false;
        LoginTextBox.IsEnabled = false;
        PasswordBox.IsEnabled = false;
        CaptchaTextBox.IsEnabled = false;
        RefreshCaptchaButton.IsEnabled = false;
    }

    private void ShowError(string text)
    {
        ErrorTextBlock.Text = text;
        ErrorBorder.Visibility = Visibility.Visible;
    }

    private void HideError() => ErrorBorder.Visibility = Visibility.Collapsed;
}
