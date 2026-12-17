SELECT o.id, c.name, o.total_cents, o.created_at
FROM orders o
JOIN customers c ON c.id = o.customer_id
WHERE o.created_at >= :day AND o.created_at < date(:day, '+1 day')
  AND (o.created_at, o.id) < (:after_created, :after_id)
ORDER BY o.created_at DESC, o.id DESC
LIMIT :size;
