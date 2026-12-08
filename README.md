# ServiceCenter_IS — информационная система сервисного центра

Учебный проект по УП.07 (ПМ.07 «Соадминистрирование и автоматизация баз данных и серверов»).

## Назначение

WPF-приложение для автоматизации работы сервисного центра: ведение справочника
услуг, оформление и сопровождение заявок клиентов, разграничение прав доступа
(клиент, менеджер, администратор), встроенный чат поддержки.

## Стек

- .NET 8 / WPF
- Entity Framework Core 8 (Database First)
- PostgreSQL 17, провайдер Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11
- pgAdmin 4 (администрирование БД)
- MS Visio (ER-диаграмма)

## Структура репозитория

```
ServiceCenter_IS/
├── database/ServiceCenter.sql   — скрипт создания БД и тестовых данных
├── docs/                        — спецификация, ER-диаграмма (PNG) и StyleGuide.md
├── src/ServiceCenter_IS/        — исходный код WPF-приложения
│   ├── DataBase/                — модели EF Core (Scaffold-DbContext)
│   ├── Resources/               — иконки, изображения, стили, цвета
│   ├── Services/                — сервис авторизации
│   ├── MainWindow.xaml          — окно входа
│   └── MainMenuWindow.xaml      — главное окно
└── ServiceCenter_IS.sln
```

## База данных

- Сервер: `localhost:5432`, пользователь `postgres`
- База: `ServiceCenter`, схема: `"ServiceCenter"`
- Таблицы: `Roles`, `Authorization`, `Users`, `Services`, `Statuses`, `Orders`,
  `SupportMessages`

Скрипт `database/ServiceCenter.sql` создаёт схему, таблицы, индексы, ограничения
целостности и наполняет базу тестовыми данными.

## Запуск

1. Выполнить `database/ServiceCenter.sql` в pgAdmin (Query Tool).
2. Открыть `ServiceCenter_IS.sln` в Visual Studio 2022.
3. Проверить строку подключения в `DataBase/ServiceCenterContext.cs`.
4. Запустить проект (F5).

Тестовые учётные записи:

| Логин | Пароль | Роль |
|---|---|---|
| `admin_sc` | `Admin2026!` | Администратор |
| `mgr_smirnov` | `MgrPass123` | Менеджер |
| `client_petrov` | `Client456` | Клиент |
| `client_orlova` | `Client789` | Клиент |

## Ветки

Работа по практическим работам велась в отдельных ветках:

- `PR1_2` — проектирование БД, Use-Case диаграмма;
- `PR1_3` — создание схемы БД в pgAdmin, ER-диаграмма;
- `PR1_4` — подключение EF Core, Scaffold-DbContext;
- `PR2_1` — ресурсы и стили WPF, работа с Git;
- `PR2_2` — форма авторизации с проверкой данных из БД.
