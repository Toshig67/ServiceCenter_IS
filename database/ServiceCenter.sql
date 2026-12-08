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
-- 4. Справочник скидок
-- ------------------------------------------------------------
CREATE TABLE "Discounts" (
    discount_id       SERIAL         PRIMARY KEY,
    discount_name     VARCHAR(100)   NOT NULL UNIQUE,
    discount_percent  INTEGER        NOT NULL CHECK (discount_percent BETWEEN 0 AND 100),
    description       TEXT
);

-- ------------------------------------------------------------
-- 5. Справочник услуг сервисного центра
-- ------------------------------------------------------------
CREATE TABLE "Services" (
    service_id        SERIAL         PRIMARY KEY,
    discount_id       INTEGER        REFERENCES "Discounts"(discount_id),
    name              VARCHAR(150)   NOT NULL,
    description       TEXT           NOT NULL,
    price             NUMERIC(10,2)  NOT NULL CHECK (price >= 0),
    duration_minutes  INTEGER        NOT NULL CHECK (duration_minutes > 0)
);

-- ------------------------------------------------------------
-- 6. Категории запчастей
-- ------------------------------------------------------------
CREATE TABLE "Categories" (
    category_id    SERIAL        PRIMARY KEY,
    category_name  VARCHAR(100)  NOT NULL UNIQUE,
    description    TEXT
);

-- ------------------------------------------------------------
-- 7. Запчасти и комплектующие
-- ------------------------------------------------------------
CREATE TABLE "Parts" (
    part_id          SERIAL         PRIMARY KEY,
    category_id      INTEGER        NOT NULL REFERENCES "Categories"(category_id),
    part_name        VARCHAR(150)   NOT NULL,
    characteristics  VARCHAR(300),
    manufacturer     VARCHAR(100),
    price            NUMERIC(10,2)  NOT NULL CHECK (price >= 0),
    stock_quantity   INTEGER        NOT NULL DEFAULT 0 CHECK (stock_quantity >= 0)
);

-- ------------------------------------------------------------
-- 8. Справочник статусов заявок
-- ------------------------------------------------------------
CREATE TABLE "Statuses" (
    status_id    SERIAL       PRIMARY KEY,
    status_name  VARCHAR(50)  NOT NULL UNIQUE
);

-- ------------------------------------------------------------
-- 9. Заявки на оказание услуг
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
    cost              NUMERIC(10,2)  NOT NULL CHECK (cost >= 0)
);

-- ------------------------------------------------------------
-- 10. Запчасти, использованные в заявке
-- ------------------------------------------------------------
CREATE TABLE "OrderParts" (
    order_id    INTEGER        NOT NULL REFERENCES "Orders"(order_id) ON DELETE CASCADE,
    part_id     INTEGER        NOT NULL REFERENCES "Parts"(part_id),
    quantity    INTEGER        NOT NULL DEFAULT 1 CHECK (quantity > 0),
    unit_price  NUMERIC(10,2)  NOT NULL CHECK (unit_price >= 0),
    PRIMARY KEY (order_id, part_id)
);

-- ------------------------------------------------------------
-- 11. Сообщения встроенного чата поддержки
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
CREATE INDEX idx_services_discount   ON "Services"(discount_id);
CREATE INDEX idx_parts_category      ON "Parts"(category_id);
CREATE INDEX idx_orders_client       ON "Orders"(client_id);
CREATE INDEX idx_orders_manager      ON "Orders"(manager_id);
CREATE INDEX idx_orders_service      ON "Orders"(service_id);
CREATE INDEX idx_orders_status       ON "Orders"(status_id);
CREATE INDEX idx_orderparts_part     ON "OrderParts"(part_id);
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

INSERT INTO "Discounts" (discount_name, discount_percent, description) VALUES
    ('Сезонная акция',            7,  'Скидка на популярные виды работ в осенний период'),
    ('Скидка на чистку',          10, 'Скидка при заказе чистки системы охлаждения'),
    ('Скидка на замену дисплея',  5,  'Скидка при замене матрицы ноутбука'),
    ('Скидка на восстановление данных', 15, 'Скидка на работы по восстановлению информации'),
    ('Скидка постоянного клиента', 20, 'Скидка для клиентов с повторными обращениями');

INSERT INTO "Services" (discount_id, name, description, price, duration_minutes) VALUES
    (NULL, 'Диагностика компьютера',
     'Выявление причин неисправности ПК или ноутбука, проверка аппаратной и программной части.',
     500.00, 30),
    (2, 'Чистка системы охлаждения',
     'Разборка корпуса, удаление пыли, чистка радиаторов и вентиляторов.',
     1500.00, 60),
    (3, 'Замена дисплея ноутбука',
     'Демонтаж неисправной матрицы и установка нового дисплея с проверкой изображения.',
     4500.00, 90),
    (NULL, 'Переустановка операционной системы',
     'Резервное копирование данных, установка ОС, драйверов и базового программного обеспечения.',
     2000.00, 120),
    (NULL, 'Замена аккумулятора',
     'Диагностика цепи питания, замена аккумуляторной батареи, тестирование автономной работы.',
     2500.00, 45),
    (4, 'Восстановление данных',
     'Восстановление файлов с жёстких дисков, SSD и карт памяти при программных сбоях.',
     3500.00, 180),
    (NULL, 'Замена клавиатуры',
     'Демонтаж неисправной клавиатуры и установка новой с проверкой всех клавиш.',
     1800.00, 60),
    (NULL, 'Настройка программного обеспечения',
     'Установка и настройка офисных программ, антивируса и пользовательского ПО.',
     1000.00, 40),
    (2, 'Профилактика ноутбука',
     'Комплексная чистка, замена термопасты, проверка системы охлаждения и диагностика.',
     2200.00, 90),
    (NULL, 'Замена термопасты',
     'Разборка устройства, очистка процессора и видеокарты, нанесение новой термопасты.',
     1200.00, 45);

INSERT INTO "Categories" (category_name, description) VALUES
    ('Дисплеи',             'Матрицы и элементы подсветки для ноутбуков'),
    ('Питание',             'Аккумуляторы, блоки питания, разъёмы зарядки'),
    ('Клавиатуры и ввод',   'Клавиатуры, тачпады, шлейфы'),
    ('Накопители и память', 'SSD, жёсткие диски, модули оперативной памяти'),
    ('Охлаждение',          'Кулеры, радиаторы, термопаста, термопрокладки'),
    ('Корпусные элементы',  'Петли, крышки, крепёж и прочие детали корпуса');

INSERT INTO "Parts" (category_id, part_name, characteristics, manufacturer, price, stock_quantity) VALUES
    (1, 'Матрица 15.6" IPS',        '1920×1080, 60 Гц, 30 pin, IPS',              'BOE',      4200.00,  5),
    (1, 'Матрица 14" IPS',          '1920×1080, 60 Гц, 30 pin, IPS',              'AU Optronics', 3900.00, 3),
    (2, 'Аккумулятор ноутбука',     'Li-Ion, 3 cell, 11.1 В, 4400 мА·ч',          'ASUS',     2800.00,  8),
    (2, 'Блок питания 90 Вт',       '19.5 В, 4.62 А, разъём 4.5×3.0 мм',          'HP',       2100.00,  6),
    (3, 'Клавиатура ноутбука',      'RU/EN, подсветка, шлейф 30 pin',             'Lenovo',   1900.00,  6),
    (4, 'SSD 512 ГБ',               'SATA III, 2.5", до 550 МБ/с',                'Kingston', 3500.00, 12),
    (4, 'SSD 1 ТБ NVMe',            'PCIe 4.0, M.2 2280, до 5000 МБ/с',           'Samsung',  7800.00,  4),
    (4, 'ОЗУ DDR4 8 ГБ',            'SO-DIMM, 3200 МГц, CL22',                    'Crucial',  2400.00, 10),
    (5, 'Кулер процессора',         'Радиатор + вентилятор, 4 pin',               'Delta',    1600.00,  7),
    (5, 'Термопаста',               '8 Вт/(м·К), шприц 4 г',                      'Arctic',    450.00, 30),
    (6, 'Петли ноутбука',           'Пара, усиленный металл, для корпусов 15.6"', 'Lenovo',    850.00,  9),
    (6, 'Комплект корпусных винтов','M2×3, M2×5, M2.5×6, 40 шт.',                 'CHIP',      250.00, 20);

INSERT INTO "Statuses" (status_name) VALUES
    ('Принята'),
    ('В работе'),
    ('Готова к выдаче'),
    ('Завершена'),
    ('Отменена');

INSERT INTO "Orders"
    (client_id, manager_id, service_id, status_id, appointment_date, appointment_time, quantity, cost)
VALUES
    (3, 2, 3, 4, '2026-11-10', '10:00', 1, 4500.00),
    (4, 2, 2, 3, '2026-11-14', '12:30', 1, 1500.00),
    (3, 2, 1, 4, '2026-11-18', '09:00', 1,  500.00),
    (4, 2, 6, 2, '2026-12-01', '15:00', 1, 3500.00),
    (3, 2, 4, 1, '2026-12-05', '11:00', 1, 2000.00),
    (4, 2, 9, 5, '2026-11-20', '14:00', 1, 2200.00),
    (3, 2, 8, 4, '2026-11-25', '16:00', 2, 2000.00),
    (4, 2, 5, 4, '2026-11-28', '10:30', 1, 2500.00);

INSERT INTO "OrderParts" (order_id, part_id, quantity, unit_price) VALUES
    (1, 1,  1, 4200.00),
    (2, 10, 1,  450.00),
    (4, 7,  1, 7800.00),
    (6, 10, 1,  450.00),
    (8, 3,  1, 2800.00);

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
UNION ALL SELECT 'Discounts', COUNT(*) FROM "Discounts"
UNION ALL SELECT 'Services', COUNT(*) FROM "Services"
UNION ALL SELECT 'Categories', COUNT(*) FROM "Categories"
UNION ALL SELECT 'Parts', COUNT(*) FROM "Parts"
UNION ALL SELECT 'Statuses', COUNT(*) FROM "Statuses"
UNION ALL SELECT 'Orders', COUNT(*) FROM "Orders"
UNION ALL SELECT 'OrderParts', COUNT(*) FROM "OrderParts"
UNION ALL SELECT 'SupportMessages', COUNT(*) FROM "SupportMessages";
