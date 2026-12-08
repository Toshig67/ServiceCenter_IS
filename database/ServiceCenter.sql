-- ============================================================
--  ИС «Сервисный центр» — скрипт создания базы данных
--  СУБД: PostgreSQL 17
--  Схема: "ServiceCenter"
-- ============================================================

SET client_encoding = 'UTF8';

DROP SCHEMA IF EXISTS "ServiceCenter" CASCADE;
CREATE SCHEMA "ServiceCenter";
SET search_path TO "ServiceCenter";

-- ------------------------------------------------------------
-- 1. Справочник ролей
-- ------------------------------------------------------------
CREATE TABLE "Roles" (
    role_id    SERIAL       PRIMARY KEY,
    role_name  VARCHAR(50)  NOT NULL UNIQUE
);

-- ------------------------------------------------------------
-- 2. Учётные данные для входа в систему
-- ------------------------------------------------------------
CREATE TABLE "Authorization" (
    authorization_id  SERIAL        PRIMARY KEY,
    login             VARCHAR(50)   NOT NULL UNIQUE,
    password          VARCHAR(100)  NOT NULL
);

-- ------------------------------------------------------------
-- 3. Пользователи системы
-- ------------------------------------------------------------
CREATE TABLE "Users" (
    user_id           SERIAL        PRIMARY KEY,
    role_id           INTEGER       NOT NULL REFERENCES "Roles"(role_id),
    authorization_id  INTEGER       NOT NULL UNIQUE REFERENCES "Authorization"(authorization_id),
    last_name         VARCHAR(100)  NOT NULL,
    first_name        VARCHAR(100)  NOT NULL,
    middle_name       VARCHAR(100),
    phone             VARCHAR(20)   NOT NULL,
    email             VARCHAR(150)  NOT NULL CHECK (email LIKE '%@%.%'),
    is_blocked        BOOLEAN       NOT NULL DEFAULT FALSE
);

-- ------------------------------------------------------------
-- 4. Справочник услуг сервисного центра
-- ------------------------------------------------------------
CREATE TABLE "Services" (
    service_id        SERIAL         PRIMARY KEY,
    name              VARCHAR(150)   NOT NULL,
    description       TEXT           NOT NULL,
    price             NUMERIC(10,2)  NOT NULL CHECK (price >= 0),
    discount          INTEGER        NOT NULL DEFAULT 0 CHECK (discount BETWEEN 0 AND 100),
    duration_minutes  INTEGER        NOT NULL CHECK (duration_minutes > 0)
);

-- ------------------------------------------------------------
-- 5. Справочник статусов заявок
-- ------------------------------------------------------------
CREATE TABLE "Statuses" (
    status_id    SERIAL       PRIMARY KEY,
    status_name  VARCHAR(50)  NOT NULL UNIQUE
);

-- ------------------------------------------------------------
-- 6. Заявки на оказание услуг
-- ------------------------------------------------------------
CREATE TABLE "Orders" (
    order_id          SERIAL         PRIMARY KEY,
    client_id         INTEGER        NOT NULL REFERENCES "Users"(user_id),
    manager_id        INTEGER        REFERENCES "Users"(user_id),
    service_id        INTEGER        NOT NULL REFERENCES "Services"(service_id),
    status_id         INTEGER        NOT NULL REFERENCES "Statuses"(status_id),
    appointment_date  DATE           NOT NULL,
    appointment_time  TIME           NOT NULL,
    quantity          INTEGER        NOT NULL DEFAULT 1 CHECK (quantity > 0),
    total_sum         NUMERIC(10,2)  NOT NULL CHECK (total_sum >= 0)
);

-- ------------------------------------------------------------
-- 7. Сообщения встроенного чата поддержки
-- ------------------------------------------------------------
CREATE TABLE "SupportMessages" (
    message_id    SERIAL      PRIMARY KEY,
    sender_id     INTEGER     NOT NULL REFERENCES "Users"(user_id),
    message_text  TEXT        NOT NULL,
    sent_at       TIMESTAMP   NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ------------------------------------------------------------
-- Индексы по внешним ключам
-- ------------------------------------------------------------
CREATE INDEX idx_users_role          ON "Users"(role_id);
CREATE INDEX idx_orders_client       ON "Orders"(client_id);
CREATE INDEX idx_orders_manager      ON "Orders"(manager_id);
CREATE INDEX idx_orders_service      ON "Orders"(service_id);
CREATE INDEX idx_orders_status       ON "Orders"(status_id);
CREATE INDEX idx_messages_sender     ON "SupportMessages"(sender_id);

-- ============================================================
--  Заполнение первичными данными
-- ============================================================

INSERT INTO "Roles" (role_name) VALUES
    ('Администратор'),
    ('Менеджер'),
    ('Клиент');

INSERT INTO "Authorization" (login, password) VALUES
    ('admin_sc',      'Admin2026!'),
    ('mgr_smirnov',   'MgrPass123'),
    ('client_petrov', 'Client456'),
    ('client_orlova', 'Client789');

INSERT INTO "Users"
    (role_id, authorization_id, last_name, first_name, middle_name, phone, email, is_blocked)
VALUES
    (1, 1, 'Соколов', 'Игорь',   'Николаевич', '+7 (910) 100-10-10', 'i.sokolov@servicecenter.ru',  FALSE),
    (2, 2, 'Смирнов', 'Алексей', 'Викторович', '+7 (910) 200-20-20', 'a.smirnov@servicecenter.ru',  FALSE),
    (3, 3, 'Петров',  'Дмитрий', 'Сергеевич',  '+7 (910) 300-30-30', 'd.petrov@mail.ru',            FALSE),
    (3, 4, 'Орлова',  'Анна',    'Игоревна',   '+7 (910) 400-40-40', 'a.orlova@mail.ru',            FALSE);

INSERT INTO "Services" (name, description, price, discount, duration_minutes) VALUES
    ('Диагностика компьютера',
     'Выявление причин неисправности ПК или ноутбука, проверка аппаратной и программной части.',
     500.00, 0, 30),
    ('Чистка системы охлаждения',
     'Разборка корпуса, удаление пыли, чистка радиаторов и вентиляторов.',
     1500.00, 10, 60),
    ('Замена дисплея ноутбука',
     'Демонтаж неисправной матрицы и установка нового дисплея с проверкой изображения.',
     4500.00, 5, 90),
    ('Переустановка операционной системы',
     'Резервное копирование данных, установка ОС, драйверов и базового программного обеспечения.',
     2000.00, 0, 120),
    ('Замена аккумулятора',
     'Диагностика цепи питания, замена аккумуляторной батареи, тестирование автономной работы.',
     2500.00, 0, 45),
    ('Восстановление данных',
     'Восстановление файлов с жёстких дисков, SSD и карт памяти при программных сбоях.',
     3500.00, 15, 180),
    ('Замена клавиатуры',
     'Демонтаж неисправной клавиатуры и установка новой с проверкой всех клавиш.',
     1800.00, 0, 60),
    ('Настройка программного обеспечения',
     'Установка и настройка офисных программ, антивируса и пользовательского ПО.',
     1000.00, 0, 40),
    ('Профилактика ноутбука',
     'Комплексная чистка, замена термопасты, проверка системы охлаждения и диагностика.',
     2200.00, 10, 90),
    ('Замена термопасты',
     'Разборка устройства, очистка процессора и видеокарты, нанесение новой термопасты.',
     1200.00, 0, 45);

INSERT INTO "Statuses" (status_name) VALUES
    ('Принята'),
    ('В работе'),
    ('Готова к выдаче'),
    ('Завершена'),
    ('Отменена');

INSERT INTO "Orders"
    (client_id, manager_id, service_id, status_id, appointment_date, appointment_time, quantity, total_sum)
VALUES
    (3, 2, 3, 4, '2026-11-10', '10:00', 1, 4275.00),
    (4, 2, 2, 3, '2026-11-14', '12:30', 1, 1350.00),
    (3, 2, 1, 4, '2026-11-18', '09:00', 1, 500.00),
    (4, 2, 6, 2, '2026-12-01', '15:00', 1, 2975.00),
    (3, 2, 4, 1, '2026-12-05', '11:00', 1, 2000.00),
    (4, 2, 9, 5, '2026-11-20', '14:00', 1, 1980.00),
    (3, 2, 8, 4, '2026-11-25', '16:00', 2, 2000.00),
    (4, 2, 5, 4, '2026-11-28', '10:30', 1, 2500.00);

INSERT INTO "SupportMessages" (sender_id, message_text, sent_at) VALUES
    (3, 'Здравствуйте! Можно записаться на диагностику в субботу?', '2026-11-09 09:15:00'),
    (2, 'Добрый день! Да, свободное время с 10:00 до 14:00.', '2026-11-09 09:20:00'),
    (4, 'Подскажите, сколько займёт восстановление данных?', '2026-11-30 11:05:00'),
    (2, 'Обычно 2–3 часа, точнее скажем после диагностики.', '2026-11-30 11:12:00');

-- ============================================================
--  Проверка результата
-- ============================================================
SELECT 'Roles' AS table_name, COUNT(*) AS rows_count FROM "Roles"
UNION ALL SELECT 'Authorization', COUNT(*) FROM "Authorization"
UNION ALL SELECT 'Users', COUNT(*) FROM "Users"
UNION ALL SELECT 'Services', COUNT(*) FROM "Services"
UNION ALL SELECT 'Statuses', COUNT(*) FROM "Statuses"
UNION ALL SELECT 'Orders', COUNT(*) FROM "Orders"
UNION ALL SELECT 'SupportMessages', COUNT(*) FROM "SupportMessages";
