-- ============================================================
--  ПР 1.5. JOIN-запрос: заявки, клиенты, услуги, скидки и запчасти
--  СУБД: PostgreSQL 17, схема "ServiceCenter"
-- ============================================================

SELECT o.order_id                              AS "Заявка",
       u.last_name || ' ' || u.first_name      AS "Клиент",
       s.name                                  AS "Услуга",
       COALESCE(d.discount_name, '—')          AS "Скидка",
       o.cost                                  AS "Стоимость услуги",
       COALESCE(SUM(op.quantity * op.unit_price), 0) AS "Стоимость запчастей",
       o.cost + COALESCE(SUM(op.quantity * op.unit_price), 0) AS "Итого"
FROM "ServiceCenter"."Orders" o
JOIN "ServiceCenter"."Users" u     ON u.user_id = o.client_id
JOIN "ServiceCenter"."Services" s  ON s.service_id = o.service_id
LEFT JOIN "ServiceCenter"."Discounts" d ON d.discount_id = s.discount_id
LEFT JOIN "ServiceCenter"."OrderParts" op ON op.order_id = o.order_id
GROUP BY o.order_id, u.last_name, u.first_name, s.name,
         d.discount_name, o.cost
ORDER BY o.order_id;
