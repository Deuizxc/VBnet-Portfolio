CREATE DATABASE IF NOT EXISTS phantom_kiosk CHARACTER SET utf8mb4;
USE phantom_kiosk;

CREATE TABLE IF NOT EXISTS kiosk_setup (
    version_no INT PRIMARY KEY
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS products (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(255) NOT NULL,
    category VARCHAR(40) NOT NULL,
    description VARCHAR(500) NOT NULL DEFAULT '',
    price DECIMAL(20,2) NOT NULL,
    stock INT NOT NULL,
    photo LONGBLOB,
    active BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS orders (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    placed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at DATETIME NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'New',
    payment_status VARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    payment_method VARCHAR(50) NOT NULL,
    dining_option VARCHAR(30) NOT NULL,
    total DECIMAL(28,2) NOT NULL,
    archived BOOLEAN NOT NULL DEFAULT FALSE
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS order_items (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    order_id BIGINT NOT NULL,
    product_id BIGINT NOT NULL,
    product_name VARCHAR(255) NOT NULL,
    unit_price DECIMAL(20,2) NOT NULL,
    quantity INT NOT NULL,
    FOREIGN KEY (order_id) REFERENCES orders(id),
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;
START TRANSACTION;
INSERT IGNORE INTO kiosk_setup (version_no) VALUES (1);
SET @seed_menu = ROW_COUNT();
INSERT INTO products (name,category,description,price,stock)
SELECT name,category,description,price,stock FROM (
    SELECT 'Big Mac Meal' AS name,'Meals' AS category,'Signature Burger' AS description,199 AS price,50 AS stock
    UNION ALL SELECT '2-pc Chicken Joy','Meals','Crispy & Juicy',149,45
    UNION ALL SELECT 'Large Fries','Meals','Golden & Salted',75,120
    UNION ALL SELECT 'Coca-Cola Float','Drinks','Icy Refreshment',55,60
    UNION ALL SELECT 'Cheeseburger','Meals','Classic Cheese',89,50
    UNION ALL SELECT 'Bacon Burger','Meals','Smoky Bacon',139,50
    UNION ALL SELECT 'Lemon Iced Tea','Drinks','Fresh Brew',69,60
    UNION ALL SELECT 'Mango Shake','Drinks','Real Fruit',89,60
    UNION ALL SELECT 'Sundae Cone','Desserts','Vanilla Soft Serve',35,90
    UNION ALL SELECT 'Apple Pie','Desserts','Crisp & Warm',50,90
) AS menu WHERE @seed_menu = 1;
COMMIT;
