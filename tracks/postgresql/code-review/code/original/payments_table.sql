CREATE TABLE payments (
    id        serial PRIMARY KEY,
    order_id  integer,
    amount    real,
    currency  varchar(3),
    status    text,
    paid_at   timestamp DEFAULT now()
);
