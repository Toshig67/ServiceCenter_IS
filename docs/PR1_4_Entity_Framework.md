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

- `ServiceCenterContext.cs` — контекст EF Core с `DbSet` для семи таблиц;
- `Role.cs`, `Authorization.cs`, `User.cs`, `Service.cs`, `Status.cs`,
  `Order.cs`, `SupportMessage.cs` — классы-сущности;
- конфигурация связей, ключей, индексов и ограничений перенесена из базы.

Подключение выполняется строкой соединения в `OnConfiguring` контекста.
