# ПР 1.4. Подключение Entity Framework Core (Database First)

## Цель работы

Подключить WPF-приложение к PostgreSQL через Entity Framework Core и
сгенерировать модели данных по существующей схеме.

## Установленные пакеты

| Пакет | Версия |
|---|---|
| `Microsoft.EntityFrameworkCore` | 8.0.11 |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.11 |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.11 |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 8.0.11 |

## Команда скаффолдинга

```powershell
Scaffold-DbContext "Host=localhost;Port=5432;Database=ServiceCenter;Username=postgres;Password=postgres" `
  Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir DataBase -ContextDir DataBase `
  -Context ServiceCenterContext -Schemas ServiceCenter -Force
```

## Результат

В папке `src/ServiceCenter_IS/DataBase` созданы:

- `ServiceCenterContext.cs` — контекст EF Core с `DbSet` для одиннадцати таблиц;
- `Role.cs`, `Authorization.cs`, `User.cs`, `Discount.cs`, `Service.cs`,
  `Category.cs`, `Part.cs`, `Status.cs`, `Order.cs`, `OrderPart.cs`,
  `SupportMessage.cs` — классы-сущности;
- конфигурация связей, ключей, индексов и ограничений перенесена из базы.

## Запросы к базе данных

Главное окно загружает данные через LINQ:

```csharp
var services = context.Services
    .Include(s => s.Discount)
    .OrderBy(s => s.ServiceId)
    .Take(5)
    .ToList();

var orders = context.Orders
    .Include(o => o.Client)
    .Include(o => o.Service)
    .Include(o => o.Status)
    .OrderByDescending(o => o.OrderId)
    .Take(5)
    .ToList();
```

EF Core преобразует эти выражения в SQL-запросы с `LEFT JOIN` к таблице
`Discounts` и `JOIN` к таблицам `Users`, `Services`, `Statuses`; результат
отображается в таблицах главного окна.

Подключение выполняется строкой соединения в `OnConfiguring` контекста.
