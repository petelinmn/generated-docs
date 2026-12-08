-- after:
CREATE TABLE products (id int PRIMARY KEY, price int);
INSERT INTO products SELECT g, g FROM generate_series(1, 100) g;
