-- Однократное обновление исходной базы (unit_price в рублях -> unit_price_kopecks).
-- Перед выполнением на другой копии БД сделайте резервную копию.
PRAGMA foreign_keys=ON;
BEGIN IMMEDIATE;
DROP VIEW order_totals;
ALTER TABLE order_items RENAME TO order_items_old;
CREATE TABLE order_items (
    order_id INTEGER NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    stock_item_id INTEGER NOT NULL REFERENCES stock_items(id) ON DELETE RESTRICT,
    quantity INTEGER NOT NULL CHECK(quantity>0),
    unit_price_kopecks INTEGER NOT NULL CHECK(typeof(unit_price_kopecks)='integer' AND unit_price_kopecks>=0),
    PRIMARY KEY(order_id,stock_item_id)
);
INSERT INTO order_items(order_id,stock_item_id,quantity,unit_price_kopecks)
SELECT order_id,stock_item_id,quantity,CAST(ROUND(unit_price*100,0) AS INTEGER) FROM order_items_old;
DROP TABLE order_items_old;
CREATE VIEW order_totals AS
SELECT o.id, o.order_date, u.last_name||' '||u.first_name||' '||coalesce(u.middle_name,'') AS customer,
       COALESCE(SUM(i.quantity*i.unit_price_kopecks),0)/100.0 AS total
FROM orders o JOIN users u ON u.id=o.user_id LEFT JOIN order_items i ON i.order_id=o.id GROUP BY o.id;
CREATE TABLE IF NOT EXISTS order_receipts (
    token TEXT NOT NULL, creator_id INTEGER NOT NULL REFERENCES users(id),
    order_id INTEGER REFERENCES orders(id) ON DELETE SET NULL, PRIMARY KEY (creator_id,token)
);
COMMIT;
PRAGMA foreign_key_check;
