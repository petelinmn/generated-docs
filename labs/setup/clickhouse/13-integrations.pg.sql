-- PostgreSQL side of 13-integrations; lab.py runs it before every file of the module.
DROP TABLE IF EXISTS ch_customers, ch_city_totals;
CREATE TABLE ch_customers (id int PRIMARY KEY, name text NOT NULL, city text);
INSERT INTO ch_customers VALUES (1, 'Ann', 'Oslo'), (2, 'Bob', 'Rome'), (3, 'Eve', NULL);
CREATE TABLE ch_city_totals (city text PRIMARY KEY, total numeric(12, 2) NOT NULL);
