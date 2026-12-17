SELECT o.id, c.name, o.total_cents, o.created_at
FROM orders o, customers c
WHERE o.customer_id = c.id AND substr(o.created_at, 1, 10) = :day
ORDER BY o.created_at DESC
LIMIT :size OFFSET :offset;
