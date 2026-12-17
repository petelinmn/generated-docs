CREATE TABLE payments (
    id        integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    order_id  integer NOT NULL REFERENCES orders (id),
    amount    numeric(12, 2) NOT NULL CHECK (amount > 0),
    currency  varchar(3) NOT NULL,
    status    text NOT NULL DEFAULT 'pending' CHECK (status IN ('pending', 'paid', 'refunded')),
    paid_at   timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX payments_order_id_idx ON payments (order_id);
